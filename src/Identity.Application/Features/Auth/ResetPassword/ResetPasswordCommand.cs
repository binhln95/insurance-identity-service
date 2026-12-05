using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Auth.ResetPassword;

/// <summary>Sets a new password using the token from the reset email. Signs the user out everywhere.</summary>
public sealed record ResetPasswordCommand(string Token, string NewPassword) : ICommand<bool>;
