using Identity.Domain.Common;

namespace Identity.Domain.Tenants;

/// <summary>Per-tenant security policy. Value object: replaced as a whole, never edited in place.</summary>
public sealed record TenantSettings
{
    public const int MinimumPasswordLength = 8;

    public static TenantSettings Default { get; } = new();

    public bool MfaRequired { get; init; }

    public int PasswordMinLength { get; init; } = MinimumPasswordLength;

    public int MaxFailedLoginAttempts { get; init; } = 5;

    public int LockoutMinutes { get; init; } = 15;

    /// <summary>Whether customers may create their own account (staff and agents are always created by an admin).</summary>
    public bool AllowSelfRegistration { get; init; } = true;

    public const int PasswordMaxLength = 128;

    /// <summary>Checks a plaintext password against this tenant's policy before it is hashed.</summary>
    public void EnsurePasswordAllowed(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < PasswordMinLength)
        {
            throw new DomainException("user.password_too_short", $"Password must be at least {PasswordMinLength} characters.");
        }

        if (password.Length > PasswordMaxLength)
        {
            throw new DomainException("user.password_too_long", $"Password must be at most {PasswordMaxLength} characters.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new DomainException("user.password_too_short", "Password cannot be only whitespace.");
        }
    }

    public void Validate()
    {
        if (PasswordMinLength < MinimumPasswordLength)
        {
            throw new DomainException("tenant.settings_invalid", $"Password minimum length cannot be below {MinimumPasswordLength}.");
        }

        if (MaxFailedLoginAttempts < 1 || LockoutMinutes < 1)
        {
            throw new DomainException("tenant.settings_invalid", "Lockout attempts and duration must be positive.");
        }
    }
}
