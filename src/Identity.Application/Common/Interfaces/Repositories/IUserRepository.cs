using Identity.Domain.Tenants;
using Identity.Domain.Users;

namespace Identity.Application.Common.Interfaces.Repositories;

/// <summary>Users are always loaded with their role assignments. Deleted users are never returned.</summary>
public interface IUserRepository : IRepository<User, UserId>
{
    Task<User?> GetByEmailAsync(TenantId tenantId, Email email, CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(TenantId tenantId, Email email, CancellationToken cancellationToken = default);
}
