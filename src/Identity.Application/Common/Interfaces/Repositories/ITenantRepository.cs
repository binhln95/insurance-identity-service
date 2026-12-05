using Identity.Domain.Tenants;

namespace Identity.Application.Common.Interfaces.Repositories;

public interface ITenantRepository : IRepository<Tenant, TenantId>
{
    Task<Tenant?> GetByCodeAsync(TenantCode code, CancellationToken cancellationToken = default);

    Task<bool> CodeExistsAsync(TenantCode code, CancellationToken cancellationToken = default);
}
