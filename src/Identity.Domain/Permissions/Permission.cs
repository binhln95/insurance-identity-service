using Identity.Domain.Common;

namespace Identity.Domain.Permissions;

/// <summary>
/// Reference data: the catalogue of things a role can be allowed to do.
/// Seeded through migrations, not created at runtime.
/// </summary>
public sealed class Permission : AggregateRoot<PermissionId>
{
    public const int DescriptionMaxLength = 500;

    private Permission(PermissionId id, PermissionCode code, string? description)
        : base(id)
    {
        Code = code;
        Description = description;
    }

    private Permission()
    {
    }

    public PermissionCode Code { get; private set; } = null!;

    public string? Description { get; private set; }

    public static Permission Create(PermissionId id, PermissionCode code, string? description) =>
        new(id, code, description?.Trim());
}
