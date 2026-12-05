using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Messaging;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Sessions;
using Identity.Domain.Tenants;
using Identity.Domain.Users;

namespace Identity.Application.Features.Auth.ChangePassword;

public sealed class ChangePasswordCommandHandler(
    IRequestContext requestContext,
    IUserRepository users,
    ITenantRepository tenants,
    IPasswordHasher passwordHasher,
    SessionService sessions,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : ICommandHandler<ChangePasswordCommand, bool>
{
    public async Task<bool> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var userId = requestContext.UserId ?? throw AuthException.NotAuthenticated();

        var user = await users.GetByIdAsync(new UserId(userId), cancellationToken) ?? throw AuthException.NotAuthenticated();
        var tenant = await tenants.GetByIdAsync(user.TenantId, cancellationToken) ?? throw AuthException.NotAuthenticated();

        if (passwordHasher.Verify(user.PasswordHash, request.CurrentPassword) == PasswordCheck.Failed)
        {
            // Counts towards lockout, so a stolen access token cannot be used to brute-force the password.
            user.RecordFailedLogin(tenant.Settings, now);
            auditLog.Record(AuditEventTypes.LoginFailed, tenant.Id.Value, user.Id.Value, new { reason = "wrong_current_password" });
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw AuthException.InvalidCredentials();
        }

        tenant.Settings.EnsurePasswordAllowed(request.NewPassword);
        user.ChangePassword(passwordHasher.Hash(request.NewPassword), now);

        await sessions.RevokeAllAsync(user.Id, RevocationReason.PasswordChanged, cancellationToken);
        auditLog.Record(AuditEventTypes.PasswordChanged, tenant.Id.Value, user.Id.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
