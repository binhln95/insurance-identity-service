using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Auth.Logout;

/// <summary>Ends the session the refresh token belongs to. Idempotent: always succeeds.</summary>
public sealed record LogoutCommand(string RefreshToken) : ICommand<bool>;
