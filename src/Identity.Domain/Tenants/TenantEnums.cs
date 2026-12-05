namespace Identity.Domain.Tenants;

public enum TenantType
{
    Platform,
    Insurer,
    Broker,
    Agency,
}

public enum TenantStatus
{
    Active,
    Suspended,
}
