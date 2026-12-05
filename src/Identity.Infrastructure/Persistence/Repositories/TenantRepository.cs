using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

internal sealed class TenantRepository(IdentityDbContext db) : Repository<Tenant, TenantId>(db), ITenantRepository
{
    public Task<Tenant?> GetByCodeAsync(TenantCode code, CancellationToken cancellationToken = default) =>
        Query.FirstOrDefaultAsync(t => t.Code == code, cancellationToken);

    public Task<bool> CodeExistsAsync(TenantCode code, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(t => t.Code == code, cancellationToken);
}
