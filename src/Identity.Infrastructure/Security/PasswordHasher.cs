using Identity.Application.Common.Interfaces;
using AspNetPasswordHasher = Microsoft.AspNetCore.Identity.PasswordHasher<object>;
using AspNetResult = Microsoft.AspNetCore.Identity.PasswordVerificationResult;

namespace Identity.Infrastructure.Security;

/// <summary>
/// PBKDF2 (HMAC-SHA512, 100k iterations, random salt) via ASP.NET Core Identity's hasher.
/// The hash embeds its own parameters, so stronger settings later are detected as "rehash needed".
/// </summary>
internal sealed class PasswordHasher : IPasswordHasher
{
    private static readonly AspNetPasswordHasher Hasher = new();
    private static readonly object User = new();

    // Verified against when the account is unknown, so that path costs the same as a real check.
    private static readonly Lazy<string> DummyHash = new(() => Hasher.HashPassword(User, Guid.NewGuid().ToString()));

    public string Hash(string password) => Hasher.HashPassword(User, password);

    public PasswordCheck Verify(string? passwordHash, string password)
    {
        if (passwordHash is null)
        {
            Hasher.VerifyHashedPassword(User, DummyHash.Value, password);
            return PasswordCheck.Failed;
        }

        return Hasher.VerifyHashedPassword(User, passwordHash, password) switch
        {
            AspNetResult.Success => PasswordCheck.Success,
            AspNetResult.SuccessRehashNeeded => PasswordCheck.SuccessRehashNeeded,
            _ => PasswordCheck.Failed,
        };
    }
}
