using Identity.Domain.Permissions;

namespace Identity.Domain.Roles;

/// <summary>Child of <see cref="Role"/>: one permission granted to the role.</summary>
public sealed class RolePermission
{
    internal RolePermission(RoleId roleId, PermissionId permissionId)
    {
        RoleId = roleId;
        PermissionId = permissionId;
    }

    private RolePermission()
    {
    }

    public RoleId RoleId { get; private set; }

    public PermissionId PermissionId { get; private set; }
}
