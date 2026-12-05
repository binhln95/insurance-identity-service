using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.ApiClients;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

internal sealed class ApiClientRepository(IdentityDbContext db)
    : Repository<ApiClient, ApiClientId>(db), IApiClientRepository
{
    public Task<ApiClient?> GetByClientIdAsync(string clientId, CancellationToken cancellationToken = default) =>
        Query.FirstOrDefaultAsync(c => c.ClientId == clientId, cancellationToken);
}
