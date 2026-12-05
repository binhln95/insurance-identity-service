using Identity.Application.Features.Auth.Common;
using Identity.Application.Features.Auth.GetCurrentUser;

namespace Identity.Api.GraphQL.Types;

public sealed record RegisterInput(string TenantCode, string Email, string Password, string? DisplayName);

public sealed record RegisterPayload(Guid UserId, bool EmailVerificationRequired);

public sealed record LoginInput(string TenantCode, string Email, string Password);

public sealed record RefreshTokenInput(string RefreshToken);

public sealed record LogoutInput(string RefreshToken);

public sealed record VerifyEmailInput(string Token);

public sealed record ResendVerificationEmailInput(string TenantCode, string Email);

public sealed record ForgotPasswordInput(string TenantCode, string Email);

public sealed record ResetPasswordInput(string Token, string NewPassword);

public sealed record ChangePasswordInput(string CurrentPassword, string NewPassword);

/// <summary>Tokens returned by login and refresh. Send <c>accessToken</c> as <c>Authorization: Bearer ...</c>.</summary>
public sealed record AuthPayload(
    Guid UserId,
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt)
{
    public string TokenType => "Bearer";

    public static AuthPayload From(AuthResult result) =>
        new(result.UserId, result.AccessToken, result.AccessTokenExpiresAt, result.RefreshToken, result.RefreshTokenExpiresAt);
}

public sealed record CurrentUser(
    Guid Id,
    string Email,
    string? DisplayName,
    string UserType,
    string Status,
    bool EmailVerified,
    DateTime? LastLoginAt,
    Guid TenantId,
    string TenantCode,
    string TenantName,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions)
{
    public static CurrentUser From(CurrentUserDto dto) =>
        new(dto.Id, dto.Email, dto.DisplayName, dto.UserType, dto.Status, dto.EmailVerified, dto.LastLoginAt,
            dto.TenantId, dto.TenantCode, dto.TenantName, dto.Roles, dto.Permissions);
}
