namespace Identity.Application.Features.Auth.Common;

/// <summary>Tokens handed to the client after sign-in or refresh.</summary>
public sealed record AuthResult(
    Guid UserId,
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);
