using Identity.Domain.Permissions;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface IPermissionRepository : IRepository<Permission, PermissionId>
{
    Task<IReadOnlyList<Permission>> GetByIdsAsync(IEnumerable<PermissionId> ids, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Permission>> GetByCodesAsync(IEnumerable<PermissionCode> codes, CancellationToken cancellationToken = default);
}
