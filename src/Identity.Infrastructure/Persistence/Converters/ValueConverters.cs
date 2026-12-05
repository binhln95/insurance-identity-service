using Identity.Domain.ApiClients;
using Identity.Domain.Permissions;
using Identity.Domain.Roles;
using Identity.Domain.Sessions;
using Identity.Domain.Tenants;
using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Identity.Infrastructure.Persistence.Converters;

// Strongly-typed ids <-> uuid
internal sealed class TenantIdConverter() : ValueConverter<TenantId, Guid>(id => id.Value, value => new TenantId(value));

internal sealed class UserIdConverter() : ValueConverter<UserId, Guid>(id => id.Value, value => new UserId(value));

internal sealed class RoleIdConverter() : ValueConverter<RoleId, Guid>(id => id.Value, value => new RoleId(value));

internal sealed class PermissionIdConverter() : ValueConverter<PermissionId, Guid>(id => id.Value, value => new PermissionId(value));

internal sealed class ApiClientIdConverter() : ValueConverter<ApiClientId, Guid>(id => id.Value, value => new ApiClientId(value));

internal sealed class RefreshTokenIdConverter() : ValueConverter<RefreshTokenId, Guid>(id => id.Value, value => new RefreshTokenId(value));

internal sealed class VerificationTokenIdConverter() : ValueConverter<VerificationTokenId, Guid>(id => id.Value, value => new VerificationTokenId(value));

// Value objects <-> text
internal sealed class EmailConverter() : ValueConverter<Email, string>(email => email.Value, value => Email.Create(value));

internal sealed class TenantCodeConverter() : ValueConverter<TenantCode, string>(code => code.Value, value => TenantCode.Create(value));

internal sealed class PermissionCodeConverter() : ValueConverter<PermissionCode, string>(code => code.Value, value => PermissionCode.Create(value));

/// <summary>
/// Stores enums as snake_case text (e.g. <c>ReuseDetected</c> -> <c>reuse_detected</c>) guarded by a CHECK constraint,
/// instead of Postgres ENUM types, so adding a member is a simple migration.
/// </summary>
internal sealed class SnakeCaseEnumConverter<TEnum>() : ValueConverter<TEnum, string>(
    value => EnumNaming.ToSnakeCase(value.ToString()),
    value => Enum.Parse<TEnum>(value.Replace("_", string.Empty), true))
    where TEnum : struct, Enum;

internal static class EnumNaming
{
    public static string ToSnakeCase(string name) =>
        string.Concat(name.Select((c, i) => i > 0 && char.IsUpper(c) ? "_" + char.ToLowerInvariant(c) : char.ToLowerInvariant(c).ToString()));
}

internal static class EnumCheck
{
    /// <summary>SQL for <c>column IN ('a','b',...)</c> built from the enum's members.</summary>
    public static string In<TEnum>(string column)
        where TEnum : struct, Enum =>
        $"{column} IN ({string.Join(", ", Enum.GetNames<TEnum>().Select(n => $"'{EnumNaming.ToSnakeCase(n)}'"))})";
}
