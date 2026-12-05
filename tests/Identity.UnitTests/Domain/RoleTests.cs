using FluentAssertions;
using Identity.Domain.Common;
using Identity.Domain.Permissions;
using Identity.Domain.Roles;
using static Identity.UnitTests.Domain.DomainTestData;

namespace Identity.UnitTests.Domain;

public class RoleTests
{
    private static readonly PermissionId Read = PermissionId.New();
    private static readonly PermissionId Write = PermissionId.New();

    [Fact]
    public void Code_is_normalised_to_uppercase() =>
        TenantRole(Tenant(), "  claims_handler ").Code.Should().Be("CLAIMS_HANDLER");

    [Fact]
    public void Name_keeps_its_casing() =>
        TenantRole(Tenant(), name: "  Claims Handler ").Name.Should().Be("Claims Handler");

    [Theory]
    [InlineData("")]
    [InlineData("claims handler")]
    [InlineData("1_CLAIMS")]
    [InlineData("CLAIMS-HANDLER")]
    public void Invalid_code_is_rejected(string code) =>
        FluentActions.Invoking(() => TenantRole(Tenant(), code))
            .Should().Throw<DomainException>().Which.Code.Should().Be("role.code_invalid");

    [Fact]
    public void SetPermissions_reports_only_the_difference()
    {
        var role = TenantRole(Tenant());
        role.SetPermissions([Read], Now);
        role.ClearDomainEvents();

        role.SetPermissions([Write], Now);

        role.Permissions.Select(p => p.PermissionId).Should().Equal(Write);
        var changed = role.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<RolePermissionsChangedDomainEvent>().Subject;
        changed.Granted.Should().Equal(Write);
        changed.Revoked.Should().Equal(Read);
    }

    [Fact]
    public void SetPermissions_without_changes_raises_no_event()
    {
        var role = TenantRole(Tenant());
        role.Grant(Read, Now);
        role.ClearDomainEvents();

        role.Grant(Read, Now);

        role.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void System_role_cannot_be_renamed()
    {
        var role = Role.CreateSystemRole("PLATFORM_ADMIN", "Platform Admin", null, Now);

        FluentActions.Invoking(() => role.Rename("admin"))
            .Should().Throw<DomainException>().Which.Code.Should().Be("role.system_role_readonly");
    }

    [Fact]
    public void Role_is_available_only_to_its_tenant()
    {
        var tenant = Tenant("tenant-a");
        var role = TenantRole(tenant);

        role.IsAvailableTo(tenant.Id).Should().BeTrue();
        role.IsAvailableTo(Tenant("tenant-b").Id).Should().BeFalse();
    }
}
