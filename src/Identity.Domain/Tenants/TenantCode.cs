using System.Text.RegularExpressions;
using Identity.Domain.Common;

namespace Identity.Domain.Tenants;

/// <summary>Short, URL-safe tenant slug, e.g. <c>acme-insurance</c>. Used in login URLs and token claims.</summary>
public sealed partial record TenantCode
{
    public const int MaxLength = 63;

    private TenantCode(string value) => Value = value;

    public string Value { get; }

    public static TenantCode Create(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant() ?? string.Empty;
        if (normalized.Length is < 2 or > MaxLength || !Pattern().IsMatch(normalized))
        {
            throw new DomainException(
                "tenant.code_invalid",
                "Tenant code must be 2-63 characters of lowercase letters, digits or '-', and start and end with a letter or digit.");
        }

        return new TenantCode(normalized);
    }

    public override string ToString() => Value;

    [GeneratedRegex("^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$")]
    private static partial Regex Pattern();
}
