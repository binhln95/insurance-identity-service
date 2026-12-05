using FluentAssertions;
using Identity.Domain.ApiClients;
using Identity.Domain.Permissions;
using Identity.Domain.Roles;
using Identity.Domain.Tenants;
using Identity.Domain.Users;
using Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Identity.IntegrationTests.Persistence;

[Collection(PostgresCollection.Name)]
public class AggregatePersistenceTests(PostgresFixture fixture)
{
    private DateTime Now => fixture.Clock.UtcNow;

    [Fact]
    public async Task User_with_role_round_trips_and_events_land_in_outbox()
    {
        var (tenant, role, user) = await SeedUserWithRoleAsync();

        await using var db = fixture.CreateContext();
        var loaded = await db.Users.Include(u => u.Roles).SingleAsync(u => u.Id == user.Id);

        loaded.Email.Should().Be(user.Email);
        loaded.TenantId.Should().Be(tenant.Id);
        loaded.Status.Should().Be(UserStatus.Active);
        loaded.Roles.Should().ContainSingle().Which.RoleId.Should().Be(role.Id);
        db.Entry(loaded).Property<long>(IdentityDbContext.Version).CurrentValue.Should().Be(1);

        var messages = await db.OutboxMessages.AsNoTracking().ToListAsync();
        var eventTypes = messages.Where(m => m.Payload.Contains(user.Id.Value.ToString())).Select(m => m.Type).ToList();
        eventTypes.Should().Contain(t => t.EndsWith(nameof(UserRegisteredDomainEvent)))
            .And.Contain(t => t.EndsWith(nameof(UserRoleAssignedDomainEvent)));
    }

    [Fact]
    public async Task Changing_only_a_child_row_bumps_the_aggregate_version()
    {
        var (_, role, _) = await SeedUserWithRoleAsync();

        await using (var db = fixture.CreateContext())
        {
            var loaded = await db.Roles.Include(r => r.Permissions).SingleAsync(r => r.Id == role.Id);
            var claimRead = await db.Permissions.SingleAsync(p => p.Code == PermissionCode.Create("claim:read"));

            loaded.Grant(claimRead.Id, Now);
            await db.SaveChangesAsync();
        }

        await using var verify = fixture.CreateContext();
        var reloaded = await verify.Roles.Include(r => r.Permissions).SingleAsync(r => r.Id == role.Id);
        reloaded.Permissions.Should().HaveCount(2);
        verify.Entry(reloaded).Property<long>(IdentityDbContext.Version).CurrentValue.Should().Be(2);
    }

    [Fact]
    public async Task Concurrent_edits_of_the_same_aggregate_are_rejected()
    {
        var (_, _, user) = await SeedUserWithRoleAsync();

        await using var first = fixture.CreateContext();
        await using var second = fixture.CreateContext();
        var a = await first.Users.SingleAsync(u => u.Id == user.Id);
        var b = await second.Users.SingleAsync(u => u.Id == user.Id);

        a.UpdateDisplayName("First writer");
        await first.SaveChangesAsync();

        b.UpdateDisplayName("Second writer");
        await second.Invoking(db => db.SaveChangesAsync()).Should().ThrowAsync<DbUpdateConcurrencyException>();
    }

    [Fact]
    public async Task Email_is_unique_per_tenant_case_insensitively_but_reusable_after_delete()
    {
        var (tenant, _, user) = await SeedUserWithRoleAsync();

        await using (var db = fixture.CreateContext())
        {
            db.Users.Add(User.Register(tenant, Email.Create(user.Email.Value), null, UserType.Staff, "hash", Now));
            await db.Invoking(d => d.SaveChangesAsync()).Should().ThrowAsync<DbUpdateException>();
        }

        await using (var db = fixture.CreateContext())
        {
            var existing = await db.Users.Include(u => u.Roles).SingleAsync(u => u.Id == user.Id);
            existing.Delete(Now);
            db.Users.Add(User.Register(tenant, Email.Create(user.Email.Value), null, UserType.Staff, "hash", Now));
            await db.SaveChangesAsync();
        }

        await using var verify = fixture.CreateContext();
        (await verify.Users.CountAsync(u => u.TenantId == tenant.Id)).Should().Be(1, "the deleted user is hidden by the soft-delete filter");
        (await verify.Users.IgnoreQueryFilters().CountAsync(u => u.TenantId == tenant.Id)).Should().Be(2);
    }

    [Fact]
    public async Task Tenant_settings_and_api_client_scopes_round_trip()
    {
        var tenant = Tenant.Create(TenantCode.Create(UniqueCode()), "Broker Co", TenantType.Broker, Now);
        tenant.UpdateSettings(new TenantSettings { MfaRequired = true, PasswordMinLength = 14 });
        var client = ApiClient.Register(tenant.Id, $"client-{Guid.NewGuid():N}", "Partner", "hash",
            [PermissionCode.Create("policy:read"), PermissionCode.Create("claim:read")], null, Now);

        await using (var db = fixture.CreateContext())
        {
            db.Tenants.Add(tenant);
            db.ApiClients.Add(client);
            await db.SaveChangesAsync();
        }

        await using var verify = fixture.CreateContext();
        (await verify.Tenants.SingleAsync(t => t.Id == tenant.Id)).Settings
            .Should().Be(new TenantSettings { MfaRequired = true, PasswordMinLength = 14 });
        (await verify.ApiClients.SingleAsync(c => c.Id == client.Id)).Scopes
            .Should().Equal("claim:read", "policy:read");
    }

    private async Task<(Tenant Tenant, Role Role, User User)> SeedUserWithRoleAsync()
    {
        await using var db = fixture.CreateContext();

        var tenant = Tenant.Create(TenantCode.Create(UniqueCode()), "Acme Insurance", TenantType.Insurer, Now);
        var policyRead = await db.Permissions.SingleAsync(p => p.Code == PermissionCode.Create("policy:read"));

        var role = Role.CreateTenantRole(tenant.Id, "UNDERWRITER", "Underwriter", null, Now);
        role.Grant(policyRead.Id, Now);

        var user = User.Register(tenant, Email.Create("Jane@Acme.com"), "Jane", UserType.Staff, "hash", Now);
        user.VerifyEmail(Now);
        user.AssignRole(role, grantedBy: null, expiresAt: null, Now);

        db.Tenants.Add(tenant);
        db.Roles.Add(role);
        db.Users.Add(user);
        await db.SaveChangesAsync();

        return (tenant, role, user);
    }

    private static string UniqueCode() => $"t-{Guid.NewGuid():N}"[..20];
}
