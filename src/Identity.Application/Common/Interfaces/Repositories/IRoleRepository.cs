using Identity.Domain.Roles;
using Identity.Domain.Tenants;

namespace Identity.Application.Common.Interfaces.Repositories;

/// <summary>Roles are always loaded with their permissions.</summary>
public interface IRoleRepository : IRepository<Role, RoleId>
{
    /// <summary>Roles assignable within a tenant: the tenant's own roles plus system roles.</summary>
    Task<IReadOnlyList<Role>> ListAvailableToAsync(TenantId tenantId, CancellationToken cancellationToken = default);

    /// <summary>Loads several roles with their permissions.</summary>
    Task<IReadOnlyList<Role>> ListByIdsAsync(IEnumerable<RoleId> ids, CancellationToken cancellationToken = default);

    Task<bool> CodeExistsAsync(TenantId? tenantId, string code, CancellationToken cancellationToken = default);
}
