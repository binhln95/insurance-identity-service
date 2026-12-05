using Identity.Domain.Common;

namespace Identity.Domain.ApiClients;

public readonly record struct ApiClientId(Guid Value)
{
    public static ApiClientId New() => new(Uuid7.NewGuid());

    public override string ToString() => Value.ToString();
}
