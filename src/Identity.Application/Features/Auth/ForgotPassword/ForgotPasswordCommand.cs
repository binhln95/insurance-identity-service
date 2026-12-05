using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Auth.ForgotPassword;

/// <summary>Emails a password-reset link. Always succeeds, so it cannot be used to discover accounts.</summary>
public sealed record ForgotPasswordCommand(string TenantCode, string Email) : ICommand<bool>;
