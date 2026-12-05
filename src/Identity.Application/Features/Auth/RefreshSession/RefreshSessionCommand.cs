using Identity.Application.Common.Messaging;
using Identity.Application.Features.Auth.Common;

namespace Identity.Application.Features.Auth.RefreshSession;

/// <summary>Exchanges a refresh token for a new access token and a new (rotated) refresh token.</summary>
public sealed record RefreshSessionCommand(string RefreshToken) : ICommand<AuthResult>;
