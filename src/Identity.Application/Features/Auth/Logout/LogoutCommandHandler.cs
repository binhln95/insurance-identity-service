using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Messaging;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Sessions;

namespace Identity.Application.Features.Auth.Logout;

public sealed class LogoutCommandHandler(
    IRefreshTokenRepository refreshTokens,
    ISecureTokenGenerator tokenGenerator,
    SessionService sessions,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork)
    : ICommandHandler<LogoutCommand, bool>
{
    public async Task<bool> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var token = await refreshTokens.GetByTokenHashAsync(tokenGenerator.Hash(request.RefreshToken), cancellationToken);
        if (token is null || token.IsRevoked)
        {
            return true;
        }

        await sessions.RevokeFamilyAsync(token.FamilyId, RevocationReason.Logout, cancellationToken);
        auditLog.Record(AuditEventTypes.Logout, null, token.UserId.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
