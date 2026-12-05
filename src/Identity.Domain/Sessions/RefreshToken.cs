using Identity.Domain.Common;
using Identity.Domain.Users;

namespace Identity.Domain.Sessions;

/// <summary>
/// One refresh token of a sign-in session. Only the SHA-256 hash of the token is stored.
/// Every refresh rotates the token: the old one is revoked and points to its replacement,
/// and all tokens of one sign-in share a <see cref="FamilyId"/>.
/// Presenting a rotated token again means it was stolen, so the whole family is revoked.
/// </summary>
public sealed class RefreshToken : AggregateRoot<RefreshTokenId>
{
    public const int TokenHashMaxLength = 128;
    public const int IpAddressMaxLength = 64;
    public const int UserAgentMaxLength = 512;

    private RefreshToken(
        RefreshTokenId id,
        UserId userId,
        string tokenHash,
        Guid familyId,
        DateTime issuedAt,
        DateTime expiresAt,
        string? ipAddress,
        string? userAgent)
        : base(id)
    {
        UserId = userId;
        TokenHash = tokenHash;
        FamilyId = familyId;
        IssuedAt = issuedAt;
        ExpiresAt = expiresAt;
        IpAddress = Truncate(ipAddress, IpAddressMaxLength);
        UserAgent = Truncate(userAgent, UserAgentMaxLength);
    }

    private RefreshToken()
    {
    }

    public UserId UserId { get; private set; }

    public string TokenHash { get; private set; } = null!;

    public Guid FamilyId { get; private set; }

    public DateTime IssuedAt { get; private set; }

    public DateTime ExpiresAt { get; private set; }

    public string? IpAddress { get; private set; }

    public string? UserAgent { get; private set; }

    public DateTime? RevokedAt { get; private set; }

    public RevocationReason? RevokedReason { get; private set; }

    public RefreshTokenId? ReplacedById { get; private set; }

    public bool IsRevoked => RevokedAt is not null;

    public bool IsActive(DateTime utcNow) => !IsRevoked && ExpiresAt > utcNow;

    /// <summary>A token that was rotated and is now presented again.</summary>
    public bool IsReuseOfRotatedToken => RevokedReason == RevocationReason.Rotated;

    /// <summary>Starts a new session (a new token family).</summary>
    public static RefreshToken IssueNew(
        UserId userId,
        string tokenHash,
        DateTime utcNow,
        TimeSpan lifetime,
        string? ipAddress,
        string? userAgent)
    {
        Guard.Utc(utcNow, nameof(utcNow));
        return new RefreshToken(
            RefreshTokenId.New(),
            userId,
            Guard.NotEmpty(tokenHash, "refresh_token.hash_invalid", "Token hash", TokenHashMaxLength),
            Uuid7.NewGuid(),
            utcNow,
            utcNow.Add(lifetime),
            ipAddress,
            userAgent);
    }

    /// <summary>
    /// Revokes this token and issues its replacement in the same family.
    /// The family keeps the original expiry, so a session cannot be extended forever by refreshing.
    /// </summary>
    public RefreshToken Rotate(string newTokenHash, DateTime utcNow, string? ipAddress, string? userAgent)
    {
        if (!IsActive(utcNow))
        {
            throw new DomainException("refresh_token.inactive", "Only an active refresh token can be rotated.");
        }

        var next = new RefreshToken(
            RefreshTokenId.New(),
            UserId,
            Guard.NotEmpty(newTokenHash, "refresh_token.hash_invalid", "Token hash", TokenHashMaxLength),
            FamilyId,
            utcNow,
            ExpiresAt,
            ipAddress,
            userAgent);

        Revoke(RevocationReason.Rotated, utcNow);
        ReplacedById = next.Id;
        return next;
    }

    public void Revoke(RevocationReason reason, DateTime utcNow)
    {
        if (IsRevoked)
        {
            return;
        }

        RevokedAt = utcNow;
        RevokedReason = reason;
    }

    private static string? Truncate(string? value, int maxLength) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Length <= maxLength ? value : value[..maxLength];
}
