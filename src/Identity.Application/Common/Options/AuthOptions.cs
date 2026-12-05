namespace Identity.Application.Common.Options;

/// <summary>Lifetimes of the tokens this service hands out. Bound from the "Auth" configuration section.</summary>
public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    /// <summary>How long a sign-in session lasts. Refreshing does not extend it.</summary>
    public int RefreshTokenDays { get; set; } = 14;

    public int EmailVerificationHours { get; set; } = 24;

    public int PasswordResetMinutes { get; set; } = 60;

    public TimeSpan RefreshTokenLifetime => TimeSpan.FromDays(RefreshTokenDays);

    public TimeSpan EmailVerificationLifetime => TimeSpan.FromHours(EmailVerificationHours);

    public TimeSpan PasswordResetLifetime => TimeSpan.FromMinutes(PasswordResetMinutes);
}
