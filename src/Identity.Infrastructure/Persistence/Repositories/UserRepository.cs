using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Tenants;
using Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(IdentityDbContext db) : Repository<User, UserId>(db), IUserRepository
{
    // Soft-deleted users are hidden by the global query filter in UserConfiguration.
    protected override IQueryable<User> Query => Set.Include(u => u.Roles);

    public Task<User?> GetByEmailAsync(TenantId tenantId, Email email, CancellationToken cancellationToken = default) =>
        Query.FirstOrDefaultAsync(u => u.TenantId == tenantId && u.Email == email, cancellationToken);

    public Task<bool> EmailExistsAsync(TenantId tenantId, Email email, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(u => u.TenantId == tenantId && u.Email == email, cancellationToken);
}
