using Identity.Domain.Common;
using Identity.Domain.Tenants;

namespace Identity.Domain.ApiClients;

public sealed record ApiClientRegisteredDomainEvent(ApiClientId ApiClientId, TenantId? TenantId, string ClientId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record ApiClientSecretRotatedDomainEvent(ApiClientId ApiClientId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record ApiClientDisabledDomainEvent(ApiClientId ApiClientId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);
