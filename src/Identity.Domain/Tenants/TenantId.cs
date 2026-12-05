using Identity.Domain.Common;

namespace Identity.Domain.Tenants;

public readonly record struct TenantId(Guid Value)
{
    public static TenantId New() => new(Uuid7.NewGuid());

    public override string ToString() => Value.ToString();
}
