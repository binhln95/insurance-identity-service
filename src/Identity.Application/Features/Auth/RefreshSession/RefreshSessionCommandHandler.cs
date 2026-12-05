using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Messaging;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Sessions;
using Identity.Domain.Tenants;
using Identity.Domain.Users;

namespace Identity.Application.Features.Auth.RefreshSession;

public sealed class RefreshSessionCommandHandler(
    IRefreshTokenRepository refreshTokens,
    IUserRepository users,
    ITenantRepository tenants,
    ISecureTokenGenerator tokenGenerator,
    SessionService sessions,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : ICommandHandler<RefreshSessionCommand, AuthResult>
{
    public async Task<AuthResult> Handle(RefreshSessionCommand request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var current = await refreshTokens.GetByTokenHashAsync(tokenGenerator.Hash(request.RefreshToken), cancellationToken)
            ?? throw AuthException.InvalidRefreshToken();

        if (current.IsRevoked)
        {
            if (current.IsReuseOfRotatedToken)
            {
                // A token that was already exchanged is back: someone else holds a copy. End the whole session.
                await sessions.RevokeFamilyAsync(current.FamilyId, RevocationReason.ReuseDetected, cancellationToken);
                auditLog.Record(AuditEventTypes.TokenReuseDetected, null, current.UserId.Value, new { familyId = current.FamilyId });
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            throw AuthException.InvalidRefreshToken();
        }

        if (!current.IsActive(now))
        {
            throw AuthException.InvalidRefreshToken();
        }

        var user = await users.GetByIdAsync(current.UserId, cancellationToken);
        var tenant = user is null ? null : await tenants.GetByIdAsync(user.TenantId, cancellationToken);
        if (user is null || tenant is null || !tenant.IsActive || !user.CanSignIn(now))
        {
            await sessions.RevokeFamilyAsync(current.FamilyId, RevocationReason.AccountInactive, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw AuthException.InvalidRefreshToken();
        }

        var result = await sessions.RotateAsync(current, user, tenant, cancellationToken);
        auditLog.Record(AuditEventTypes.TokenRefreshed, tenant.Id.Value, user.Id.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return result;
    }
}
