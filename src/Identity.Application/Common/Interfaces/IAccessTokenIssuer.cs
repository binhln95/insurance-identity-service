namespace Identity.Application.Common.Interfaces;

public sealed record AccessTokenRequest(
    Guid UserId,
    Guid TenantId,
    string TenantCode,
    string Email,
    string UserType,
    Guid SecurityStamp,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> Permissions);

public sealed record IssuedAccessToken(string Token, DateTime ExpiresAt);

/// <summary>Creates the short-lived, signed access token (JWT) that other services trust.</summary>
public interface IAccessTokenIssuer
{
    IssuedAccessToken Issue(AccessTokenRequest request);
}
