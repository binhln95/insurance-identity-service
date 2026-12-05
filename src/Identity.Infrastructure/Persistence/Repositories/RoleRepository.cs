using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Roles;
using Identity.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

internal sealed class RoleRepository(IdentityDbContext db) : Repository<Role, RoleId>(db), IRoleRepository
{
    protected override IQueryable<Role> Query => Set.Include(r => r.Permissions);

    public async Task<IReadOnlyList<Role>> ListAvailableToAsync(TenantId tenantId, CancellationToken cancellationToken = default) =>
        await Query
            .Where(r => r.TenantId == null || r.TenantId == tenantId)
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Role>> ListByIdsAsync(IEnumerable<RoleId> ids, CancellationToken cancellationToken = default)
    {
        var wanted = ids.Distinct().ToList();
        return await Query.AsNoTracking().Where(r => wanted.Contains(r.Id)).ToListAsync(cancellationToken);
    }

    public Task<bool> NameExistsAsync(TenantId? tenantId, string name, CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLowerInvariant();
        return Set.AnyAsync(r => r.TenantId == tenantId && r.Name == normalized, cancellationToken);
    }
}
