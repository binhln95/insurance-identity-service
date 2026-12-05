using Identity.Application.Common.Exceptions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;

namespace Identity.Application.Features.Auth.Common;

/// <summary>Issues and redeems single-use email tokens (verify email, reset password).</summary>
public sealed class OneTimeTokenService(
    IVerificationTokenRepository verificationTokens,
    ISecureTokenGenerator tokenGenerator,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Issues a new token and voids any earlier unused one for the same purpose,
    /// so only the most recent email link works. Returns the plaintext token to send.
    /// </summary>
    public async Task<string> IssueAsync(UserId userId, VerificationPurpose purpose, TimeSpan lifetime, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        foreach (var previous in await verificationTokens.ListUsableAsync(userId, purpose, now, cancellationToken))
        {
            previous.Invalidate(now);
        }

        var token = tokenGenerator.Generate();
        verificationTokens.Add(VerificationToken.Issue(userId, purpose, tokenGenerator.Hash(token), now, lifetime));
        return token;
    }

    /// <summary>Marks the token as used. Throws <see cref="AuthException"/> when it is unknown, used or expired.</summary>
    public async Task<VerificationToken> RedeemAsync(string token, VerificationPurpose purpose, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var stored = await verificationTokens.GetByTokenHashAsync(tokenGenerator.Hash(token), cancellationToken);
        if (stored is null || stored.Purpose != purpose || !stored.IsUsable(now))
        {
            throw AuthException.InvalidToken();
        }

        stored.Consume(purpose, now);
        return stored;
    }
}
