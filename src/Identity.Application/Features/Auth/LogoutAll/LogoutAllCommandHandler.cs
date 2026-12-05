using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Messaging;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Sessions;
using Identity.Domain.Users;

namespace Identity.Application.Features.Auth.LogoutAll;

public sealed class LogoutAllCommandHandler(
    IRequestContext requestContext,
    SessionService sessions,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork)
    : ICommandHandler<LogoutAllCommand, bool>
{
    public async Task<bool> Handle(LogoutAllCommand request, CancellationToken cancellationToken)
    {
        var userId = requestContext.UserId ?? throw AuthException.NotAuthenticated();

        await sessions.RevokeAllAsync(new UserId(userId), RevocationReason.LogoutAll, cancellationToken);
        auditLog.Record(AuditEventTypes.LogoutAll, null, userId);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
