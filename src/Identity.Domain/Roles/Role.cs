using System.Text.RegularExpressions;
using Identity.Domain.Common;
using Identity.Domain.Permissions;
using Identity.Domain.Tenants;

namespace Identity.Domain.Roles;

/// <summary>
/// A named set of permissions. A role either belongs to one tenant, or is a system role
/// (<see cref="TenantId"/> is null) available in every tenant and editable only by the platform.
/// </summary>
public sealed partial class Role : AggregateRoot<RoleId>
{
    public const int CodeMaxLength = 50;
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 500;

    private readonly List<RolePermission> _permissions = [];

    private Role(RoleId id, TenantId? tenantId, string code, string name, string? description, bool isSystem)
        : base(id)
    {
        TenantId = tenantId;
        Code = code;
        Name = name;
        Description = description;
        IsSystem = isSystem;
    }

    private Role()
    {
    }

    /// <summary>Owning tenant; null for a system role.</summary>
    public TenantId? TenantId { get; private set; }

    /// <summary>
    /// Stable, machine-readable identifier in UPPER_SNAKE_CASE, e.g. <c>UNDERWRITER</c>.
    /// Unique within its scope (the tenant, or all system roles) and never changed after creation.
    /// Access tokens carry role codes, not display names.
    /// </summary>
    public string Code { get; private set; } = null!;

    /// <summary>Display name, e.g. "Claims Officer".</summary>
    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    /// <summary>System roles are shared by all tenants and cannot be changed through tenant administration.</summary>
    public bool IsSystem { get; private set; }

    public IReadOnlyCollection<RolePermission> Permissions => _permissions.AsReadOnly();

    public static Role CreateSystemRole(string code, string name, string? description, DateTime utcNow) =>
        Create(null, code, name, description, isSystem: true, utcNow);

    public static Role CreateTenantRole(TenantId tenantId, string code, string name, string? description, DateTime utcNow) =>
        Create(tenantId, code, name, description, isSystem: false, utcNow);

    /// <summary>Trims and upper-cases a role code, and checks it is UPPER_SNAKE_CASE.</summary>
    public static string NormalizeCode(string? code)
    {
        var normalized = code?.Trim().ToUpperInvariant() ?? string.Empty;
        if (normalized.Length > CodeMaxLength || !CodePattern().IsMatch(normalized))
        {
            throw new DomainException("role.code_invalid", $"'{code}' is not a valid role code. Expected UPPER_SNAKE_CASE, e.g. CLAIMS_OFFICER.");
        }

        return normalized;
    }

    /// <summary>Whether a user of <paramref name="tenantId"/> may be assigned this role.</summary>
    public bool IsAvailableTo(TenantId tenantId) => TenantId is null || TenantId == tenantId;

    public bool HasPermission(PermissionId permissionId) => _permissions.Exists(p => p.PermissionId == permissionId);

    public void Rename(string name)
    {
        EnsureEditable();
        Name = NormalizeName(name);
    }

    public void UpdateDescription(string? description)
    {
        EnsureEditable();
        Description = NormalizeDescription(description);
    }

    /// <summary>Replaces the role's permissions with exactly <paramref name="permissionIds"/>.</summary>
    public void SetPermissions(IEnumerable<PermissionId> permissionIds, DateTime utcNow)
    {
        var target = permissionIds.ToHashSet();
        var current = _permissions.Select(p => p.PermissionId).ToHashSet();

        var granted = target.Except(current).ToList();
        var revoked = current.Except(target).ToList();
        if (granted.Count == 0 && revoked.Count == 0)
        {
            return;
        }

        _permissions.RemoveAll(p => revoked.Contains(p.PermissionId));
        _permissions.AddRange(granted.Select(id => new RolePermission(Id, id)));

        RaiseDomainEvent(new RolePermissionsChangedDomainEvent(Id, granted, revoked, utcNow));
    }

    public void Grant(PermissionId permissionId, DateTime utcNow) =>
        SetPermissions(_permissions.Select(p => p.PermissionId).Append(permissionId), utcNow);

    public void Revoke(PermissionId permissionId, DateTime utcNow) =>
        SetPermissions(_permissions.Select(p => p.PermissionId).Where(id => id != permissionId), utcNow);

    private static Role Create(TenantId? tenantId, string code, string name, string? description, bool isSystem, DateTime utcNow)
    {
        Guard.Utc(utcNow, nameof(utcNow));

        var role = new Role(RoleId.New(), tenantId, NormalizeCode(code), NormalizeName(name), NormalizeDescription(description), isSystem);
        role.RaiseDomainEvent(new RoleCreatedDomainEvent(role.Id, tenantId, role.Code, role.Name, utcNow));
        return role;
    }

    private void EnsureEditable()
    {
        if (IsSystem)
        {
            throw new DomainException("role.system_role_readonly", $"System role '{Code}' cannot be modified.");
        }
    }

    private static string NormalizeName(string name) =>
        Guard.NotEmpty(name, "role.name_invalid", "Role name", NameMaxLength);

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description)
            ? null
            : Guard.NotEmpty(description, "role.description_invalid", "Role description", DescriptionMaxLength);

    [GeneratedRegex("^[A-Z][A-Z0-9_]*$")]
    private static partial Regex CodePattern();
}
