using System.Security.Cryptography;
using System.Text;
using Identity.Application.Common.Interfaces;

namespace Identity.Infrastructure.Security;

/// <summary>256-bit random tokens, URL-safe. Stored as SHA-256 hex: fast to look up, useless if the database leaks.</summary>
internal sealed class SecureTokenGenerator : ISecureTokenGenerator
{
    public string Generate() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    public string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
}
