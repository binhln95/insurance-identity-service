namespace Identity.Application.Common.Interfaces;

/// <summary>
/// Records security-relevant events. Entries are saved with the next <see cref="IUnitOfWork.SaveChangesAsync"/>,
/// so they commit or roll back together with the change they describe.
/// </summary>
public interface IAuditLog
{
    void Record(string eventType, Guid? tenantId, Guid? userId, object? data = null);
}

public static class AuditEventTypes
{
    public const string UserRegistered = "user_registered";
    public const string EmailVerified = "email_verified";
    public const string LoginSucceeded = "login_succeeded";
    public const string LoginFailed = "login_failed";
    public const string UserLockedOut = "user_locked_out";
    public const string TokenRefreshed = "token_refreshed";
    public const string TokenReuseDetected = "token_reuse_detected";
    public const string Logout = "logout";
    public const string LogoutAll = "logout_all";
    public const string PasswordResetRequested = "password_reset_requested";
    public const string PasswordReset = "password_reset";
    public const string PasswordChanged = "password_changed";
}
