namespace Identity.Application.Common.Interfaces;

public interface IEmailSender
{
    Task SendEmailVerificationAsync(string email, string token, CancellationToken cancellationToken = default);

    Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken = default);
}
