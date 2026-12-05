using Identity.Domain.Common;
using Identity.Domain.Users;

namespace Identity.Domain.VerificationTokens;

/// <summary>
/// A single-use token sent by email (verify address, reset password). Only its hash is stored.
/// </summary>
public sealed class VerificationToken : AggregateRoot<VerificationTokenId>
{
    private VerificationToken(
        VerificationTokenId id,
        UserId userId,
        VerificationPurpose purpose,
        string tokenHash,
        DateTime issuedAt,
        DateTime expiresAt)
        : base(id)
    {
        UserId = userId;
        Purpose = purpose;
        TokenHash = tokenHash;
        IssuedAt = issuedAt;
        ExpiresAt = expiresAt;
    }

    private VerificationToken()
    {
    }

    public UserId UserId { get; private set; }

    public VerificationPurpose Purpose { get; private set; }

    public string TokenHash { get; private set; } = null!;

    public DateTime IssuedAt { get; private set; }

    public DateTime ExpiresAt { get; private set; }

    public DateTime? ConsumedAt { get; private set; }

    public bool IsUsable(DateTime utcNow) => ConsumedAt is null && ExpiresAt > utcNow;

    public static VerificationToken Issue(UserId userId, VerificationPurpose purpose, string tokenHash, DateTime utcNow, TimeSpan lifetime)
    {
        Guard.Utc(utcNow, nameof(utcNow));
        return new VerificationToken(
            VerificationTokenId.New(),
            userId,
            purpose,
            Guard.NotEmpty(tokenHash, "verification_token.hash_invalid", "Token hash", 128),
            utcNow,
            utcNow.Add(lifetime));
    }

    /// <summary>Uses the token. Throws when it was already used, has expired, or is for another purpose.</summary>
    public void Consume(VerificationPurpose expectedPurpose, DateTime utcNow)
    {
        if (Purpose != expectedPurpose || !IsUsable(utcNow))
        {
            throw new DomainException("verification_token.invalid", "The token is invalid or has expired.");
        }

        ConsumedAt = utcNow;
    }

    /// <summary>Voids an unused token, e.g. because a newer one was sent.</summary>
    public void Invalidate(DateTime utcNow)
    {
        if (ConsumedAt is null)
        {
            ConsumedAt = utcNow;
        }
    }
}
