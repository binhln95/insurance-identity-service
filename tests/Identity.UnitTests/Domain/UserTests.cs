using FluentAssertions;
using Identity.Domain.Common;
using Identity.Domain.Roles;
using Identity.Domain.Tenants;
using Identity.Domain.Users;
using static Identity.UnitTests.Domain.DomainTestData;

namespace Identity.UnitTests.Domain;

public class UserTests
{
    [Fact]
    public void Register_creates_pending_user_and_raises_event()
    {
        var user = User();

        user.Status.Should().Be(UserStatus.Pending);
        user.PasswordChangedAt.Should().Be(Now);
        user.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<UserRegisteredDomainEvent>();
    }

    [Fact]
    public void Register_in_suspended_tenant_is_rejected()
    {
        var tenant = Tenant();
        tenant.Suspend(Now);

        FluentActions.Invoking(() => User(tenant))
            .Should().Throw<DomainException>().Which.Code.Should().Be("user.tenant_inactive");
    }

    [Fact]
    public void VerifyEmail_activates_pending_user()
    {
        var user = User();

        user.VerifyEmail(Now);

        user.Status.Should().Be(UserStatus.Active);
        user.EmailVerifiedAt.Should().Be(Now);
        user.CanSignIn(Now).Should().BeTrue();
    }

    [Fact]
    public void Pending_user_cannot_sign_in() =>
        User().CanSignIn(Now).Should().BeFalse();

    [Fact]
    public void Reaching_failed_login_limit_locks_the_account_until_lockout_ends()
    {
        var user = ActiveUser();
        var policy = new TenantSettings { MaxFailedLoginAttempts = 3, LockoutMinutes = 10 };

        for (var i = 0; i < 3; i++)
        {
            user.RecordFailedLogin(policy, Now);
        }

        user.Status.Should().Be(UserStatus.Locked);
        user.IsLockedOut(Now.AddMinutes(5)).Should().BeTrue();
        user.CanSignIn(Now.AddMinutes(5)).Should().BeFalse();
        user.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<UserLockedOutDomainEvent>();

        user.CanSignIn(Now.AddMinutes(11)).Should().BeTrue();
        user.RecordSuccessfulLogin(Now.AddMinutes(11));
        user.Status.Should().Be(UserStatus.Active);
        user.FailedLoginCount.Should().Be(0);
    }

    [Fact]
    public void ChangePassword_rotates_security_stamp()
    {
        var user = ActiveUser();
        var stamp = user.SecurityStamp;

        user.ChangePassword("hash-2", Now);

        user.PasswordHash.Should().Be("hash-2");
        user.SecurityStamp.Should().NotBe(stamp);
        user.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<UserPasswordChangedDomainEvent>();
    }

    [Fact]
    public void AssignRole_adds_role_and_rotates_stamp()
    {
        var tenant = Tenant();
        var user = ActiveUser(tenant);
        var role = TenantRole(tenant);
        var stamp = user.SecurityStamp;

        user.AssignRole(role, grantedBy: null, expiresAt: null, Now);

        user.HasActiveRole(role.Id, Now).Should().BeTrue();
        user.SecurityStamp.Should().NotBe(stamp);
    }

    [Fact]
    public void AssignRole_twice_with_same_expiry_is_a_no_op()
    {
        var tenant = Tenant();
        var user = ActiveUser(tenant);
        var role = TenantRole(tenant);

        user.AssignRole(role, null, null, Now);
        user.AssignRole(role, null, null, Now);

        user.Roles.Should().ContainSingle();
        user.DomainEvents.Should().ContainSingle();
    }

    [Fact]
    public void Role_of_another_tenant_cannot_be_assigned()
    {
        var user = ActiveUser(Tenant("tenant-a"));
        var foreignRole = TenantRole(Tenant("tenant-b"));

        FluentActions.Invoking(() => user.AssignRole(foreignRole, null, null, Now))
            .Should().Throw<DomainException>().Which.Code.Should().Be("user.role_other_tenant");
    }

    [Fact]
    public void System_role_can_be_assigned_in_any_tenant()
    {
        var user = ActiveUser();
        var systemRole = Role.CreateSystemRole("PLATFORM_ADMIN", "Platform Admin", null, Now);

        user.AssignRole(systemRole, null, null, Now);

        user.HasActiveRole(systemRole.Id, Now).Should().BeTrue();
    }

    [Fact]
    public void Expired_role_is_not_active()
    {
        var tenant = Tenant();
        var user = ActiveUser(tenant);
        var role = TenantRole(tenant);

        user.AssignRole(role, null, Now.AddDays(1), Now);

        user.HasActiveRole(role.Id, Now.AddDays(2)).Should().BeFalse();
    }

    [Fact]
    public void Delete_anonymises_personal_data_and_blocks_further_changes()
    {
        var tenant = Tenant();
        var user = ActiveUser(tenant);
        user.AssignRole(TenantRole(tenant), null, null, Now);

        user.Delete(Now);

        user.IsDeleted.Should().BeTrue();
        user.Email.Value.Should().EndWith("@deleted.invalid");
        user.DisplayName.Should().BeNull();
        user.PasswordHash.Should().BeNull();
        user.Roles.Should().BeEmpty();
        user.CanSignIn(Now).Should().BeFalse();
        FluentActions.Invoking(() => user.ChangePassword("x", Now))
            .Should().Throw<DomainException>().Which.Code.Should().Be("user.deleted");
    }
}
