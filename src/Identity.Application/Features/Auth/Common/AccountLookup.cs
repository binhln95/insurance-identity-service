using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Common;
using Identity.Domain.Tenants;
using Identity.Domain.Users;

namespace Identity.Application.Features.Auth.Common;

/// <summary>
/// Finds a tenant and a user from raw client input without throwing on malformed values,
/// so anonymous endpoints can answer "not found" the same way for every kind of bad input.
/// </summary>
public sealed class AccountLookup(ITenantRepository tenants, IUserRepository users)
{
    public async Task<Tenant?> FindActiveTenantAsync(string tenantCode, CancellationToken cancellationToken)
    {
        if (!TryCreate(() => TenantCode.Create(tenantCode), out var code))
        {
            return null;
        }

        var tenant = await tenants.GetByCodeAsync(code!, cancellationToken);
        return tenant is { IsActive: true } ? tenant : null;
    }

    public async Task<(Tenant? Tenant, User? User)> FindUserAsync(string tenantCode, string email, CancellationToken cancellationToken)
    {
        var tenant = await FindActiveTenantAsync(tenantCode, cancellationToken);
        if (tenant is null || !TryCreate(() => Email.Create(email), out var parsedEmail))
        {
            return (tenant, null);
        }

        return (tenant, await users.GetByEmailAsync(tenant.Id, parsedEmail!, cancellationToken));
    }

    private static bool TryCreate<T>(Func<T> create, out T? value)
        where T : class
    {
        try
        {
            value = create();
            return true;
        }
        catch (DomainException)
        {
            value = null;
            return false;
        }
    }
}
