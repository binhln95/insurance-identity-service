using Identity.Domain.Common;

namespace Identity.Domain.Tenants;

public sealed record TenantCreatedDomainEvent(TenantId TenantId, string Code, TenantType Type, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record TenantSuspendedDomainEvent(TenantId TenantId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record TenantReactivatedDomainEvent(TenantId TenantId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);
