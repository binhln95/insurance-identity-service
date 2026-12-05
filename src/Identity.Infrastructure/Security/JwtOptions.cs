using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Infrastructure.Security;

/// <summary>Bound from the "Jwt" configuration section.</summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; set; } = null!;

    [Required]
    public string Audience { get; set; } = null!;

    /// <summary>HMAC-SHA256 key, at least 32 characters. Must come from a secret store outside development.</summary>
    [Required]
    [MinLength(32)]
    public string SigningKey { get; set; } = null!;

    [Range(1, 60)]
    public int AccessTokenMinutes { get; set; } = 15;

    public SymmetricSecurityKey CreateSigningKey() => new(Encoding.UTF8.GetBytes(SigningKey));
}

/// <summary>Claim names in the access token.</summary>
public static class IdentityClaims
{
    public const string Subject = "sub";
    public const string TenantId = "tenant_id";
    public const string Tenant = "tenant";
    public const string Email = "email";
    public const string UserType = "user_type";
    public const string SecurityStamp = "sstamp";
    public const string Role = "role";
    public const string Permission = "permission";
}
