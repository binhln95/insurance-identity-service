using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Messaging;
using Identity.Application.Common.Options;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;
using Microsoft.Extensions.Options;

namespace Identity.Application.Features.Auth.ForgotPassword;

public sealed class ForgotPasswordCommandHandler(
    AccountLookup lookup,
    OneTimeTokenService oneTimeTokens,
    IEmailSender emailSender,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IOptions<AuthOptions> options)
    : ICommandHandler<ForgotPasswordCommand, bool>
{
    public async Task<bool> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var (tenant, user) = await lookup.FindUserAsync(request.TenantCode, request.Email, cancellationToken);
        if (tenant is null || user is null || user.Status == UserStatus.Disabled)
        {
            return true;
        }

        var token = await oneTimeTokens.IssueAsync(user.Id, VerificationPurpose.PasswordReset, options.Value.PasswordResetLifetime, cancellationToken);
        auditLog.Record(AuditEventTypes.PasswordResetRequested, tenant.Id.Value, user.Id.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await emailSender.SendPasswordResetAsync(user.Email.Value, token, cancellationToken);
        return true;
    }
}
