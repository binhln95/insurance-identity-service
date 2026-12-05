using Identity.Domain.Common;
using Identity.Domain.Roles;
using Identity.Domain.Tenants;

namespace Identity.Domain.Users;

public sealed record UserRegisteredDomainEvent(UserId UserId, TenantId TenantId, string Email, UserType UserType, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record UserEmailVerifiedDomainEvent(UserId UserId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record UserEmailChangedDomainEvent(UserId UserId, string OldEmail, string NewEmail, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record UserPasswordChangedDomainEvent(UserId UserId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record UserLockedOutDomainEvent(UserId UserId, DateTime LockoutUntil, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record UserRoleAssignedDomainEvent(UserId UserId, RoleId RoleId, UserId? GrantedBy, DateTime? ExpiresAt, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record UserRoleRevokedDomainEvent(UserId UserId, RoleId RoleId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record UserDisabledDomainEvent(UserId UserId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

public sealed record UserEnabledDomainEvent(UserId UserId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);

/// <summary>The user was erased. Other services should remove or anonymise data they hold for this id.</summary>
public sealed record UserDeletedDomainEvent(UserId UserId, TenantId TenantId, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);
