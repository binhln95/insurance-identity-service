using Identity.Domain.Common;

namespace Identity.Domain.Users;

public readonly record struct UserId(Guid Value)
{
    public static UserId New() => new(Uuid7.NewGuid());

    public override string ToString() => Value.ToString();
}
