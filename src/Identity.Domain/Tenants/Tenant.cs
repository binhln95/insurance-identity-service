using Identity.Domain.Common;

namespace Identity.Domain.Tenants;

/// <summary>An organisation on the platform (insurer, broker, agency) or the platform itself.</summary>
public sealed class Tenant : AggregateRoot<TenantId>
{
    public const int NameMaxLength = 200;

    private Tenant(TenantId id, TenantCode code, string name, TenantType type)
        : base(id)
    {
        Code = code;
        Name = name;
        Type = type;
        Status = TenantStatus.Active;
        Settings = TenantSettings.Default;
    }

    private Tenant()
    {
    }

    public TenantCode Code { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    public TenantType Type { get; private set; }

    public TenantStatus Status { get; private set; }

    public TenantSettings Settings { get; private set; } = TenantSettings.Default;

    public bool IsActive => Status == TenantStatus.Active;

    public static Tenant Create(TenantCode code, string name, TenantType type, DateTime utcNow)
    {
        Guard.Utc(utcNow, nameof(utcNow));

        var tenant = new Tenant(TenantId.New(), code, Guard.NotEmpty(name, "tenant.name_invalid", "Tenant name", NameMaxLength), type);
        tenant.RaiseDomainEvent(new TenantCreatedDomainEvent(tenant.Id, code.Value, type, utcNow));
        return tenant;
    }

    public void Rename(string name) =>
        Name = Guard.NotEmpty(name, "tenant.name_invalid", "Tenant name", NameMaxLength);

    public void UpdateSettings(TenantSettings settings)
    {
        settings.Validate();
        Settings = settings;
    }

    public void Suspend(DateTime utcNow)
    {
        if (Type == TenantType.Platform)
        {
            throw new DomainException("tenant.platform_cannot_be_suspended", "The platform tenant cannot be suspended.");
        }

        if (Status == TenantStatus.Suspended)
        {
            return;
        }

        Status = TenantStatus.Suspended;
        RaiseDomainEvent(new TenantSuspendedDomainEvent(Id, utcNow));
    }

    public void Reactivate(DateTime utcNow)
    {
        if (Status == TenantStatus.Active)
        {
            return;
        }

        Status = TenantStatus.Active;
        RaiseDomainEvent(new TenantReactivatedDomainEvent(Id, utcNow));
    }
}
