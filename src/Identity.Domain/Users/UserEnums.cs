namespace Identity.Domain.Users;

public enum UserType
{
    /// <summary>Policyholder using customer-facing channels.</summary>
    Customer,

    /// <summary>Agent or broker selling on behalf of a tenant.</summary>
    Agent,

    /// <summary>Employee of a tenant or of the platform.</summary>
    Staff,

    /// <summary>Non-human account acting as a user (e.g. batch jobs).</summary>
    Service,
}

public enum UserStatus
{
    /// <summary>Registered, email not verified yet.</summary>
    Pending,

    Active,

    /// <summary>Temporarily locked after too many failed logins.</summary>
    Locked,

    /// <summary>Switched off by an administrator, or deleted.</summary>
    Disabled,
}
