using Identity.Domain.Roles;
using Identity.Domain.Tenants;
using Identity.Domain.Users;

namespace Identity.UnitTests.Domain;

internal static class DomainTestData
{
    public static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc);

    public static Tenant Tenant(string code = "acme-insurance") =>
        Identity.Domain.Tenants.Tenant.Create(TenantCode.Create(code), "Acme Insurance", TenantType.Insurer, Now);

    public static User User(Tenant? tenant = null, string email = "jane@acme.com") =>
        Identity.Domain.Users.User.Register(tenant ?? Tenant(), Email.Create(email), "Jane", UserType.Staff, "hash-1", Now);

    public static User ActiveUser(Tenant? tenant = null)
    {
        var user = User(tenant);
        user.VerifyEmail(Now);
        user.ClearDomainEvents();
        return user;
    }

    public static Role TenantRole(Tenant tenant, string code = "UNDERWRITER", string name = "Underwriter") =>
        Role.CreateTenantRole(tenant.Id, code, name, null, Now);
}
