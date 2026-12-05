namespace Identity.Domain.Sessions;

public enum RevocationReason
{
    /// <summary>Replaced by a newer token of the same family during refresh.</summary>
    Rotated,

    /// <summary>The user signed out of this session.</summary>
    Logout,

    /// <summary>The user signed out of every session.</summary>
    LogoutAll,

    /// <summary>A token that had already been rotated was presented again: the family is treated as stolen.</summary>
    ReuseDetected,

    /// <summary>The password changed or was reset.</summary>
    PasswordChanged,

    /// <summary>The account can no longer sign in (disabled, deleted, tenant suspended).</summary>
    AccountInactive,
}
