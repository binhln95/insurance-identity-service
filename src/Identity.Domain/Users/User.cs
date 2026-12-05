using Identity.Domain.Common;
using Identity.Domain.Roles;
using Identity.Domain.Tenants;

namespace Identity.Domain.Users;

/// <summary>
/// A person or service account that can sign in, belonging to exactly one tenant.
/// Owns its role assignments; credentials are stored as hashes produced by the application layer.
/// </summary>
public sealed class User : AggregateRoot<UserId>
{
    public const int DisplayNameMaxLength = 200;

    private readonly List<UserRole> _roles = [];

    private User(UserId id, TenantId tenantId, Email email, string? displayName, UserType userType, string? passwordHash, DateTime utcNow)
        : base(id)
    {
        TenantId = tenantId;
        Email = email;
        DisplayName = displayName;
        UserType = userType;
        PasswordHash = passwordHash;
        PasswordChangedAt = passwordHash is null ? null : utcNow;
        SecurityStamp = Guid.NewGuid();
        Status = UserStatus.Pending;
    }

    private User()
    {
    }

    public TenantId TenantId { get; private set; }

    public Email Email { get; private set; } = null!;

    public DateTime? EmailVerifiedAt { get; private set; }

    /// <summary>Null for accounts that sign in only through an external identity provider.</summary>
    public string? PasswordHash { get; private set; }

    public DateTime? PasswordChangedAt { get; private set; }

    /// <summary>
    /// Changes whenever credentials or permissions change. Tokens carrying an older stamp must be rejected.
    /// </summary>
    public Guid SecurityStamp { get; private set; }

    public string? DisplayName { get; private set; }

    public UserType UserType { get; private set; }

    public UserStatus Status { get; private set; }

    public int FailedLoginCount { get; private set; }

    public DateTime? LockoutUntil { get; private set; }

    public DateTime? LastLoginAt { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public IReadOnlyCollection<UserRole> Roles => _roles.AsReadOnly();

    public bool IsDeleted => DeletedAt is not null;

    public static User Register(
        Tenant tenant,
        Email email,
        string? displayName,
        UserType userType,
        string? passwordHash,
        DateTime utcNow)
    {
        Guard.Utc(utcNow, nameof(utcNow));

        if (!tenant.IsActive)
        {
            throw new DomainException("user.tenant_inactive", $"Tenant '{tenant.Code}' is not active.");
        }

        var user = new User(UserId.New(), tenant.Id, email, NormalizeDisplayName(displayName), userType, NormalizePasswordHash(passwordHash), utcNow);
        user.RaiseDomainEvent(new UserRegisteredDomainEvent(user.Id, tenant.Id, email.Value, userType, utcNow));
        return user;
    }

    // ---------- Sign-in ----------

    public bool IsLockedOut(DateTime utcNow) => Status == UserStatus.Locked && LockoutUntil > utcNow;

    /// <summary>Whether the account may sign in at <paramref name="utcNow"/> (credentials are checked elsewhere).</summary>
    public bool CanSignIn(DateTime utcNow) =>
        !IsDeleted && (Status == UserStatus.Active || (Status == UserStatus.Locked && !IsLockedOut(utcNow)));

    public void RecordSuccessfulLogin(DateTime utcNow)
    {
        if (!CanSignIn(utcNow))
        {
            throw new DomainException("user.cannot_sign_in", $"User cannot sign in while {Status.ToString().ToLowerInvariant()}.");
        }

        Status = UserStatus.Active;
        FailedLoginCount = 0;
        LockoutUntil = null;
        LastLoginAt = utcNow;
    }

    /// <summary>Counts a failed attempt and locks the account when the tenant's limit is reached.</summary>
    public void RecordFailedLogin(TenantSettings policy, DateTime utcNow)
    {
        EnsureNotDeleted();
        if (IsLockedOut(utcNow))
        {
            return;
        }

        FailedLoginCount++;
        if (FailedLoginCount < policy.MaxFailedLoginAttempts)
        {
            return;
        }

        Status = UserStatus.Locked;
        LockoutUntil = utcNow.AddMinutes(policy.LockoutMinutes);
        FailedLoginCount = 0;
        RaiseDomainEvent(new UserLockedOutDomainEvent(Id, LockoutUntil.Value, utcNow));
    }

    public void Unlock()
    {
        EnsureNotDeleted();
        if (Status != UserStatus.Locked)
        {
            return;
        }

        Status = UserStatus.Active;
        LockoutUntil = null;
        FailedLoginCount = 0;
    }

    // ---------- Credentials ----------

    public void VerifyEmail(DateTime utcNow)
    {
        EnsureNotDeleted();
        if (EmailVerifiedAt is not null)
        {
            return;
        }

        EmailVerifiedAt = utcNow;
        if (Status == UserStatus.Pending)
        {
            Status = UserStatus.Active;
        }

        RaiseDomainEvent(new UserEmailVerifiedDomainEvent(Id, utcNow));
    }

    /// <summary>Changes the email. The caller must have checked uniqueness within the tenant.</summary>
    public void ChangeEmail(Email newEmail, DateTime utcNow)
    {
        EnsureNotDeleted();
        if (newEmail == Email)
        {
            return;
        }

        var oldEmail = Email;
        Email = newEmail;
        EmailVerifiedAt = null;
        RotateSecurityStamp();
        RaiseDomainEvent(new UserEmailChangedDomainEvent(Id, oldEmail.Value, newEmail.Value, utcNow));
    }

    public void ChangePassword(string passwordHash, DateTime utcNow)
    {
        EnsureNotDeleted();
        PasswordHash = NormalizePasswordHash(passwordHash)
            ?? throw new DomainException("user.password_invalid", "Password hash is required.");
        PasswordChangedAt = utcNow;
        RotateSecurityStamp();
        RaiseDomainEvent(new UserPasswordChangedDomainEvent(Id, utcNow));
    }

    /// <summary>
    /// Replaces the hash of the same password with a stronger one (e.g. after the hashing algorithm was upgraded).
    /// The password itself is unchanged, so sessions stay valid and no event is raised.
    /// </summary>
    public void UpgradePasswordHash(string passwordHash)
    {
        EnsureNotDeleted();
        PasswordHash = NormalizePasswordHash(passwordHash)
            ?? throw new DomainException("user.password_invalid", "Password hash is required.");
    }

    public void UpdateDisplayName(string? displayName)
    {
        EnsureNotDeleted();
        DisplayName = NormalizeDisplayName(displayName);
    }

    // ---------- Roles ----------

    public bool HasActiveRole(RoleId roleId, DateTime utcNow) =>
        _roles.Exists(r => r.RoleId == roleId && r.IsActive(utcNow));

    /// <summary>
    /// Grants <paramref name="role"/>. Re-assigning an existing role updates its expiry.
    /// The role must be a system role or belong to the user's tenant.
    /// </summary>
    public void AssignRole(Role role, UserId? grantedBy, DateTime? expiresAt, DateTime utcNow)
    {
        EnsureNotDeleted();

        if (!role.IsAvailableTo(TenantId))
        {
            throw new DomainException("user.role_other_tenant", $"Role '{role.Name}' belongs to another tenant.");
        }

        if (expiresAt <= utcNow)
        {
            throw new DomainException("user.role_expiry_invalid", "Role expiry must be in the future.");
        }

        var existing = _roles.Find(r => r.RoleId == role.Id);
        if (existing is not null)
        {
            if (existing.ExpiresAt == expiresAt)
            {
                return;
            }

            existing.Extend(expiresAt);
        }
        else
        {
            _roles.Add(new UserRole(Id, role.Id, grantedBy, utcNow, expiresAt));
        }

        RotateSecurityStamp();
        RaiseDomainEvent(new UserRoleAssignedDomainEvent(Id, role.Id, grantedBy, expiresAt, utcNow));
    }

    public void RevokeRole(RoleId roleId, DateTime utcNow)
    {
        EnsureNotDeleted();
        if (_roles.RemoveAll(r => r.RoleId == roleId) == 0)
        {
            return;
        }

        RotateSecurityStamp();
        RaiseDomainEvent(new UserRoleRevokedDomainEvent(Id, roleId, utcNow));
    }

    // ---------- Lifecycle ----------

    public void Disable(DateTime utcNow)
    {
        EnsureNotDeleted();
        if (Status == UserStatus.Disabled)
        {
            return;
        }

        Status = UserStatus.Disabled;
        RotateSecurityStamp();
        RaiseDomainEvent(new UserDisabledDomainEvent(Id, utcNow));
    }

    public void Enable(DateTime utcNow)
    {
        EnsureNotDeleted();
        if (Status != UserStatus.Disabled)
        {
            return;
        }

        Status = EmailVerifiedAt is null ? UserStatus.Pending : UserStatus.Active;
        RaiseDomainEvent(new UserEnabledDomainEvent(Id, utcNow));
    }

    /// <summary>
    /// Soft-deletes and anonymises the account (right to erasure): personal data and credentials are removed,
    /// only the id survives so audit history stays linkable.
    /// </summary>
    public void Delete(DateTime utcNow)
    {
        if (IsDeleted)
        {
            return;
        }

        Email = Email.Create($"deleted-{Id.Value:N}@deleted.invalid");
        EmailVerifiedAt = null;
        DisplayName = null;
        PasswordHash = null;
        PasswordChangedAt = null;
        LockoutUntil = null;
        FailedLoginCount = 0;
        _roles.Clear();
        Status = UserStatus.Disabled;
        DeletedAt = utcNow;
        RotateSecurityStamp();
        RaiseDomainEvent(new UserDeletedDomainEvent(Id, TenantId, utcNow));
    }

    private void RotateSecurityStamp() => SecurityStamp = Guid.NewGuid();

    private void EnsureNotDeleted()
    {
        if (IsDeleted)
        {
            throw new DomainException("user.deleted", "The user has been deleted.");
        }
    }

    private static string? NormalizeDisplayName(string? displayName) =>
        string.IsNullOrWhiteSpace(displayName)
            ? null
            : Guard.NotEmpty(displayName, "user.display_name_invalid", "Display name", DisplayNameMaxLength);

    private static string? NormalizePasswordHash(string? passwordHash) =>
        string.IsNullOrWhiteSpace(passwordHash) ? null : passwordHash;
}
