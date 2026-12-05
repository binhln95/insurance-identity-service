using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Auth.Register;

/// <summary>Self-registration of a customer account. The account stays pending until the email is verified.</summary>
public sealed record RegisterCommand(string TenantCode, string Email, string Password, string? DisplayName)
    : ICommand<RegisterResult>;

public sealed record RegisterResult(Guid UserId, bool EmailVerificationRequired);
