using Identity.Domain.Common;

namespace Identity.Domain.VerificationTokens;

public readonly record struct VerificationTokenId(Guid Value)
{
    public static VerificationTokenId New() => new(Uuid7.NewGuid());

    public override string ToString() => Value.ToString();
}
