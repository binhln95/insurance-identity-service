using Identity.Domain.Common;

namespace Identity.Domain.Sessions;

public readonly record struct RefreshTokenId(Guid Value)
{
    public static RefreshTokenId New() => new(Uuid7.NewGuid());

    public override string ToString() => Value.ToString();
}
