using FluentAssertions;
using Identity.Domain.Common;
using Identity.Domain.Tenants;
using static Identity.UnitTests.Domain.DomainTestData;

namespace Identity.UnitTests.Domain;

public class TenantTests
{
    [Fact]
    public void Create_starts_active_with_default_settings_and_raises_event()
    {
        var tenant = Tenant();

        tenant.Status.Should().Be(TenantStatus.Active);
        tenant.Settings.Should().Be(TenantSettings.Default);
        tenant.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<TenantCreatedDomainEvent>();
    }

    [Fact]
    public void Suspend_and_reactivate_raise_events_once()
    {
        var tenant = Tenant();
        tenant.ClearDomainEvents();

        tenant.Suspend(Now);
        tenant.Suspend(Now);
        tenant.Reactivate(Now);

        tenant.DomainEvents.Select(e => e.GetType()).Should()
            .Equal(typeof(TenantSuspendedDomainEvent), typeof(TenantReactivatedDomainEvent));
    }

    [Fact]
    public void Platform_tenant_cannot_be_suspended()
    {
        var platform = Identity.Domain.Tenants.Tenant.Create(TenantCode.Create("platform"), "Platform", TenantType.Platform, Now);

        FluentActions.Invoking(() => platform.Suspend(Now))
            .Should().Throw<DomainException>().Which.Code.Should().Be("tenant.platform_cannot_be_suspended");
    }

    [Fact]
    public void Settings_below_minimum_password_length_are_rejected() =>
        FluentActions.Invoking(() => Tenant().UpdateSettings(new TenantSettings { PasswordMinLength = 4 }))
            .Should().Throw<DomainException>();
}
