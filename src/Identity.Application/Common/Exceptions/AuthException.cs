namespace Identity.Application.Common.Exceptions;

/// <summary>
/// An expected authentication outcome the client must handle (wrong password, locked account, expired token...).
/// <see cref="Code"/> is stable and returned to the client.
/// </summary>
public sealed class AuthException(string code, string message, IReadOnlyDictionary<string, object?>? details = null)
    : Exception(message)
{
    public string Code { get; } = code;

    public IReadOnlyDictionary<string, object?> Details { get; } = details ?? new Dictionary<string, object?>();

    public static AuthException InvalidCredentials() =>
        new(AuthErrorCodes.InvalidCredentials, "The email or password is incorrect.");

    public static AuthException AccountLocked(DateTime? lockoutUntil) =>
        new(AuthErrorCodes.AccountLocked, "The account is temporarily locked after too many failed attempts.",
            new Dictionary<string, object?> { ["lockoutUntil"] = lockoutUntil });

    public static AuthException AccountDisabled() =>
        new(AuthErrorCodes.AccountDisabled, "The account is disabled.");

    public static AuthException EmailNotVerified() =>
        new(AuthErrorCodes.EmailNotVerified, "The email address has not been verified yet.");

    public static AuthException InvalidRefreshToken() =>
        new(AuthErrorCodes.InvalidRefreshToken, "The refresh token is invalid or has expired. Sign in again.");

    public static AuthException InvalidToken() =>
        new(AuthErrorCodes.InvalidToken, "The link is invalid or has expired.");

    public static AuthException TenantNotFound() =>
        new(AuthErrorCodes.TenantNotFound, "The organisation was not found.");

    public static AuthException SelfRegistrationDisabled() =>
        new(AuthErrorCodes.SelfRegistrationDisabled, "This organisation does not allow self-registration.");

    public static AuthException EmailAlreadyRegistered() =>
        new(AuthErrorCodes.EmailAlreadyRegistered, "An account with this email already exists.");

    public static AuthException NotAuthenticated() =>
        new(AuthErrorCodes.NotAuthenticated, "You must be signed in.");
}

public static class AuthErrorCodes
{
    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    public const string AccountLocked = "ACCOUNT_LOCKED";
    public const string AccountDisabled = "ACCOUNT_DISABLED";
    public const string EmailNotVerified = "EMAIL_NOT_VERIFIED";
    public const string InvalidRefreshToken = "INVALID_REFRESH_TOKEN";
    public const string InvalidToken = "INVALID_TOKEN";
    public const string TenantNotFound = "TENANT_NOT_FOUND";
    public const string SelfRegistrationDisabled = "SELF_REGISTRATION_DISABLED";
    public const string EmailAlreadyRegistered = "EMAIL_ALREADY_REGISTERED";
    public const string NotAuthenticated = "NOT_AUTHENTICATED";
}
