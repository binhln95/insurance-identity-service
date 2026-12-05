using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Options;
using Identity.Domain.Permissions;
using Identity.Domain.Roles;
using Identity.Domain.Sessions;
using Identity.Domain.Tenants;
using Identity.Domain.Users;
using Microsoft.Extensions.Options;

namespace Identity.Application.Features.Auth.Common;

/// <summary>
/// Issues, rotates and revokes sign-in sessions (refresh token + access token).
/// Changes are only staged; the calling handler commits them through <see cref="IUnitOfWork"/>.
/// </summary>
public sealed class SessionService(
    IRefreshTokenRepository refreshTokens,
    IRoleRepository roles,
    IPermissionRepository permissions,
    IAccessTokenIssuer accessTokenIssuer,
    ISecureTokenGenerator tokenGenerator,
    IRequestContext requestContext,
    IDateTimeProvider clock,
    IOptions<AuthOptions> options)
{
    /// <summary>Starts a new session (new refresh-token family) after a successful sign-in.</summary>
    public async Task<AuthResult> StartAsync(User user, Tenant tenant, CancellationToken cancellationToken)
    {
        var token = tokenGenerator.Generate();
        var refreshToken = RefreshToken.IssueNew(
            user.Id,
            tokenGenerator.Hash(token),
            clock.UtcNow,
            options.Value.RefreshTokenLifetime,
            requestContext.IpAddress,
            requestContext.UserAgent);

        refreshTokens.Add(refreshToken);
        return await CreateResultAsync(user, tenant, token, refreshToken, cancellationToken);
    }

    /// <summary>Rotates <paramref name="current"/> and returns fresh tokens with up-to-date roles and permissions.</summary>
    public async Task<AuthResult> RotateAsync(RefreshToken current, User user, Tenant tenant, CancellationToken cancellationToken)
    {
        var token = tokenGenerator.Generate();
        var next = current.Rotate(tokenGenerator.Hash(token), clock.UtcNow, requestContext.IpAddress, requestContext.UserAgent);

        refreshTokens.Add(next);
        return await CreateResultAsync(user, tenant, token, next, cancellationToken);
    }

    public async Task RevokeFamilyAsync(Guid familyId, RevocationReason reason, CancellationToken cancellationToken)
    {
        foreach (var token in await refreshTokens.ListActiveByFamilyAsync(familyId, cancellationToken))
        {
            token.Revoke(reason, clock.UtcNow);
        }
    }

    public async Task RevokeAllAsync(UserId userId, RevocationReason reason, CancellationToken cancellationToken)
    {
        foreach (var token in await refreshTokens.ListActiveByUserAsync(userId, cancellationToken))
        {
            token.Revoke(reason, clock.UtcNow);
        }
    }

    /// <summary>Resolves the user's currently active roles into role codes and permission codes.</summary>
    public async Task<UserAccess> GetAccessAsync(User user, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var roleIds = user.Roles.Where(r => r.IsActive(now)).Select(r => r.RoleId).ToList();
        if (roleIds.Count == 0)
        {
            return new UserAccess([], []);
        }

        var userRoles = await roles.ListByIdsAsync(roleIds, cancellationToken);
        var permissionIds = userRoles.SelectMany(r => r.Permissions).Select(p => p.PermissionId).Distinct();
        var granted = await permissions.GetByIdsAsync(permissionIds, cancellationToken);

        return new UserAccess(
            userRoles.Select(r => r.Code).Order().ToList(),
            granted.Select(p => p.Code.Value).Order().ToList());
    }

    private async Task<AuthResult> CreateResultAsync(
        User user,
        Tenant tenant,
        string refreshTokenValue,
        RefreshToken refreshToken,
        CancellationToken cancellationToken)
    {
        var access = await GetAccessAsync(user, cancellationToken);
        var accessToken = accessTokenIssuer.Issue(new AccessTokenRequest(
            user.Id.Value,
            tenant.Id.Value,
            tenant.Code.Value,
            user.Email.Value,
            user.UserType.ToString().ToLowerInvariant(),
            user.SecurityStamp,
            access.Roles,
            access.Permissions));

        return new AuthResult(user.Id.Value, accessToken.Token, accessToken.ExpiresAt, refreshTokenValue, refreshToken.ExpiresAt);
    }
}
