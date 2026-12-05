using Identity.Domain.Common;

namespace Identity.Domain.Roles;

public readonly record struct RoleId(Guid Value)
{
    public static RoleId New() => new(Uuid7.NewGuid());

    public override string ToString() => Value.ToString();
}
