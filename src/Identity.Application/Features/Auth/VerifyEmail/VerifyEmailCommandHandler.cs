using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Messaging;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;

namespace Identity.Application.Features.Auth.VerifyEmail;

public sealed class VerifyEmailCommandHandler(
    OneTimeTokenService oneTimeTokens,
    IUserRepository users,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : ICommandHandler<VerifyEmailCommand, bool>
{
    public async Task<bool> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var token = await oneTimeTokens.RedeemAsync(request.Token, VerificationPurpose.EmailVerification, cancellationToken);
        var user = await users.GetByIdAsync(token.UserId, cancellationToken) ?? throw AuthException.InvalidToken();

        user.VerifyEmail(clock.UtcNow);
        auditLog.Record(AuditEventTypes.EmailVerified, user.TenantId.Value, user.Id.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
