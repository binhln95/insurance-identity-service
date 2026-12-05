using Identity.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Identity.Infrastructure.Notifications;

/// <summary>
/// DEVELOPMENT ONLY: writes the email token to the log instead of sending an email,
/// so flows can be tested locally. Replace with a real provider (SMTP, SES, SendGrid...) before going live:
/// tokens in logs are credentials.
/// </summary>
internal sealed class DevelopmentEmailSender(ILogger<DevelopmentEmailSender> logger) : IEmailSender
{
    public Task SendEmailVerificationAsync(string email, string token, CancellationToken cancellationToken = default)
    {
        logger.LogWarning("[DEV EMAIL] Verify email for {Email}. Token: {Token}", email, token);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken = default)
    {
        logger.LogWarning("[DEV EMAIL] Password reset for {Email}. Token: {Token}", email, token);
        return Task.CompletedTask;
    }
}
