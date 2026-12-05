using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Auth.ResendVerificationEmail;

/// <summary>Always succeeds, whether or not the account exists, so it cannot be used to discover accounts.</summary>
public sealed record ResendVerificationEmailCommand(string TenantCode, string Email) : ICommand<bool>;
