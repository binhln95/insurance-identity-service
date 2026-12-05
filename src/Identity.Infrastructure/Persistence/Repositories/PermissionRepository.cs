using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Permissions;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

internal sealed class PermissionRepository(IdentityDbContext db)
    : Repository<Permission, PermissionId>(db), IPermissionRepository
{
    // The permission catalog is read-only reference data for most callers: list it untracked and sorted.
    public override async Task<IReadOnlyList<Permission>> ListAsync(CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().OrderBy(p => p.Code).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Permission>> GetByIdsAsync(IEnumerable<PermissionId> ids, CancellationToken cancellationToken = default)
    {
        var wanted = ids.Distinct().ToList();
        return await Set.AsNoTracking().Where(p => wanted.Contains(p.Id)).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Permission>> GetByCodesAsync(IEnumerable<PermissionCode> codes, CancellationToken cancellationToken = default)
    {
        var wanted = codes.Distinct().ToList();
        return await Set.AsNoTracking().Where(p => wanted.Contains(p.Code)).ToListAsync(cancellationToken);
    }
}
