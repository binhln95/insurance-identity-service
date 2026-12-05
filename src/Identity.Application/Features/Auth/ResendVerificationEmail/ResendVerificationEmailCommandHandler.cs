using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Messaging;
using Identity.Application.Common.Options;
using Identity.Application.Features.Auth.Common;
using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;
using Microsoft.Extensions.Options;

namespace Identity.Application.Features.Auth.ResendVerificationEmail;

public sealed class ResendVerificationEmailCommandHandler(
    AccountLookup lookup,
    OneTimeTokenService oneTimeTokens,
    IEmailSender emailSender,
    IUnitOfWork unitOfWork,
    IOptions<AuthOptions> options)
    : ICommandHandler<ResendVerificationEmailCommand, bool>
{
    public async Task<bool> Handle(ResendVerificationEmailCommand request, CancellationToken cancellationToken)
    {
        var (_, user) = await lookup.FindUserAsync(request.TenantCode, request.Email, cancellationToken);
        if (user is null || user.EmailVerifiedAt is not null || user.Status == UserStatus.Disabled)
        {
            return true;
        }

        var token = await oneTimeTokens.IssueAsync(user.Id, VerificationPurpose.EmailVerification, options.Value.EmailVerificationLifetime, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await emailSender.SendEmailVerificationAsync(user.Email.Value, token, cancellationToken);
        return true;
    }
}
