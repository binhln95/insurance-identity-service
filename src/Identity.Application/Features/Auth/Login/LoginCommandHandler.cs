using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Messaging;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Users;

namespace Identity.Application.Features.Auth.Login;

/// <summary>
/// Password sign-in. Unknown tenant, unknown email and wrong password all return the same
/// <c>INVALID_CREDENTIALS</c> error and take the same time, so accounts cannot be discovered.
/// Account state (locked, unverified, disabled) is only revealed after the password was correct,
/// except for an active lockout, which is reported first to stop further guessing.
/// </summary>
public sealed class LoginCommandHandler(
    AccountLookup lookup,
    IPasswordHasher passwordHasher,
    SessionService sessions,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : ICommandHandler<LoginCommand, AuthResult>
{
    public async Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var (tenant, user) = await lookup.FindUserAsync(request.TenantCode, request.Email, cancellationToken);

        if (tenant is null || user is null)
        {
            passwordHasher.Verify(null, request.Password); // equal timing for unknown accounts
            auditLog.Record(AuditEventTypes.LoginFailed, tenant?.Id.Value, null, new { reason = "unknown_account", email = request.Email });
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw AuthException.InvalidCredentials();
        }

        if (user.IsLockedOut(now))
        {
            throw AuthException.AccountLocked(user.LockoutUntil);
        }

        var check = passwordHasher.Verify(user.PasswordHash, request.Password);
        if (check == PasswordCheck.Failed)
        {
            user.RecordFailedLogin(tenant.Settings, now);
            var lockedNow = user.IsLockedOut(now);
            auditLog.Record(lockedNow ? AuditEventTypes.UserLockedOut : AuditEventTypes.LoginFailed,
                tenant.Id.Value, user.Id.Value, new { reason = "wrong_password", user.FailedLoginCount });
            await unitOfWork.SaveChangesAsync(cancellationToken);

            throw lockedNow ? AuthException.AccountLocked(user.LockoutUntil) : AuthException.InvalidCredentials();
        }

        if (user.Status == UserStatus.Pending)
        {
            throw AuthException.EmailNotVerified();
        }

        if (!user.CanSignIn(now))
        {
            throw AuthException.AccountDisabled();
        }

        if (check == PasswordCheck.SuccessRehashNeeded)
        {
            user.UpgradePasswordHash(passwordHasher.Hash(request.Password));
        }

        user.RecordSuccessfulLogin(now);
        var result = await sessions.StartAsync(user, tenant, cancellationToken);
        auditLog.Record(AuditEventTypes.LoginSucceeded, tenant.Id.Value, user.Id.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return result;
    }
}
