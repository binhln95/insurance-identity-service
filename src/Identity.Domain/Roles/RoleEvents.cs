using Identity.Domain.Common;
using Identity.Domain.Permissions;
using Identity.Domain.Tenants;

namespace Identity.Domain.Roles;

public sealed record RoleCreatedDomainEvent(RoleId RoleId, TenantId? TenantId, string Code, string Name, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

/// <summary>Raised when a role's permissions change. Tokens of users holding the role carry stale claims.</summary>
public sealed record RolePermissionsChangedDomainEvent(
    RoleId RoleId,
    IReadOnlyCollection<PermissionId> Granted,
    IReadOnlyCollection<PermissionId> Revoked,
    DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);
