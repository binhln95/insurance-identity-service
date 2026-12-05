using System.Security.Claims;
using Identity.Application.Common.Interfaces;
using Identity.Domain.Common;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Infrastructure.Security;

internal sealed class JwtAccessTokenIssuer(IOptions<JwtOptions> options, IDateTimeProvider clock) : IAccessTokenIssuer
{
    private static readonly JsonWebTokenHandler Handler = new();

    public IssuedAccessToken Issue(AccessTokenRequest request)
    {
        var jwt = options.Value;
        var now = clock.UtcNow;
        var expiresAt = now.AddMinutes(jwt.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(IdentityClaims.Subject, request.UserId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Uuid7.NewGuid().ToString()),
            new(IdentityClaims.TenantId, request.TenantId.ToString()),
            new(IdentityClaims.Tenant, request.TenantCode),
            new(IdentityClaims.Email, request.Email),
            new(IdentityClaims.UserType, request.UserType),
            new(IdentityClaims.SecurityStamp, request.SecurityStamp.ToString()),
        };
        claims.AddRange(request.Roles.Select(r => new Claim(IdentityClaims.Role, r)));
        claims.AddRange(request.Permissions.Select(p => new Claim(IdentityClaims.Permission, p)));

        var token = Handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = now,
            NotBefore = now,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(jwt.CreateSigningKey(), SecurityAlgorithms.HmacSha256),
        });

        return new IssuedAccessToken(token, expiresAt);
    }
}
