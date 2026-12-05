namespace Identity.Application.Common.Interfaces;

public enum PasswordCheck
{
    Failed,
    Success,

    /// <summary>Correct password, but the hash uses outdated parameters and should be replaced.</summary>
    SuccessRehashNeeded,
}

public interface IPasswordHasher
{
    string Hash(string password);

    /// <summary>
    /// Checks <paramref name="password"/> against <paramref name="passwordHash"/>.
    /// When the hash is null (unknown user, SSO-only account) it still does the same amount of work,
    /// so response time does not reveal whether an account exists.
    /// </summary>
    PasswordCheck Verify(string? passwordHash, string password);
}
