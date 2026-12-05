using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

internal sealed class VerificationTokenRepository(IdentityDbContext db)
    : Repository<VerificationToken, VerificationTokenId>(db), IVerificationTokenRepository
{
    public Task<VerificationToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        Query.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    public async Task<IReadOnlyList<VerificationToken>> ListUsableAsync(
        UserId userId,
        VerificationPurpose purpose,
        DateTime utcNow,
        CancellationToken cancellationToken = default) =>
        await Query
            .Where(t => t.UserId == userId && t.Purpose == purpose && t.ConsumedAt == null && t.ExpiresAt > utcNow)
            .ToListAsync(cancellationToken);
}
