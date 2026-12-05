using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface IVerificationTokenRepository : IRepository<VerificationToken, VerificationTokenId>
{
    Task<VerificationToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    /// <summary>Unused, unexpired tokens of a user for one purpose.</summary>
    Task<IReadOnlyList<VerificationToken>> ListUsableAsync(UserId userId, VerificationPurpose purpose, DateTime utcNow, CancellationToken cancellationToken = default);
}
