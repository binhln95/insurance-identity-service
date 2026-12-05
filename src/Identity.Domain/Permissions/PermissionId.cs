using Identity.Domain.Common;

namespace Identity.Domain.Permissions;

public readonly record struct PermissionId(Guid Value)
{
    public static PermissionId New() => new(Uuid7.NewGuid());

    public override string ToString() => Value.ToString();
}
