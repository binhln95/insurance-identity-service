using Identity.Domain.Roles;

namespace Identity.Domain.Users;

/// <summary>Child of <see cref="User"/>: a role granted to the user, optionally until <see cref="ExpiresAt"/>.</summary>
public sealed class UserRole
{
    internal UserRole(UserId userId, RoleId roleId, UserId? grantedBy, DateTime grantedAt, DateTime? expiresAt)
    {
        UserId = userId;
        RoleId = roleId;
        GrantedBy = grantedBy;
        GrantedAt = grantedAt;
        ExpiresAt = expiresAt;
    }

    private UserRole()
    {
    }

    public UserId UserId { get; private set; }

    public RoleId RoleId { get; private set; }

    public UserId? GrantedBy { get; private set; }

    public DateTime GrantedAt { get; private set; }

    public DateTime? ExpiresAt { get; private set; }

    public bool IsActive(DateTime utcNow) => ExpiresAt is null || ExpiresAt > utcNow;

    internal void Extend(DateTime? expiresAt) => ExpiresAt = expiresAt;
}
