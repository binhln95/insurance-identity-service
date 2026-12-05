using System.Text.RegularExpressions;
using Identity.Domain.Common;

namespace Identity.Domain.Permissions;

/// <summary>A permission in <c>resource:action</c> form, e.g. <c>policy:read</c> or <c>claim:approve</c>.</summary>
public sealed partial record PermissionCode
{
    public const int MaxLength = 100;

    private PermissionCode(string value) => Value = value;

    public string Value { get; }

    public string Resource => Value[..Value.IndexOf(':')];

    public string Action => Value[(Value.IndexOf(':') + 1)..];

    public static PermissionCode Create(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant() ?? string.Empty;
        if (normalized.Length > MaxLength || !Pattern().IsMatch(normalized))
        {
            throw new DomainException("permission.code_invalid", $"'{value}' is not a valid permission code. Expected 'resource:action'.");
        }

        return new PermissionCode(normalized);
    }

    public override string ToString() => Value;

    [GeneratedRegex("^[a-z][a-z0-9_]*:[a-z][a-z0-9_]*$")]
    private static partial Regex Pattern();
}
