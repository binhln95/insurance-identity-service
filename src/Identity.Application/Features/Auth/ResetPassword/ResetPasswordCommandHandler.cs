using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Messaging;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Sessions;
using Identity.Domain.Tenants;
using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;

namespace Identity.Application.Features.Auth.ResetPassword;

public sealed class ResetPasswordCommandHandler(
    OneTimeTokenService oneTimeTokens,
    IUserRepository users,
    ITenantRepository tenants,
    IPasswordHasher passwordHasher,
    SessionService sessions,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : ICommandHandler<ResetPasswordCommand, bool>
{
    public async Task<bool> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var token = await oneTimeTokens.RedeemAsync(request.Token, VerificationPurpose.PasswordReset, cancellationToken);

        var user = await users.GetByIdAsync(token.UserId, cancellationToken);
        var tenant = user is null ? null : await tenants.GetByIdAsync(user.TenantId, cancellationToken);
        if (user is null || tenant is null || user.Status == UserStatus.Disabled)
        {
            throw AuthException.InvalidToken();
        }

        tenant.Settings.EnsurePasswordAllowed(request.NewPassword);

        user.ChangePassword(passwordHasher.Hash(request.NewPassword), now);
        user.VerifyEmail(now); // the reset link proves the user controls the mailbox
        user.Unlock();

        await sessions.RevokeAllAsync(user.Id, RevocationReason.PasswordChanged, cancellationToken);
        auditLog.Record(AuditEventTypes.PasswordReset, tenant.Id.Value, user.Id.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
