using FluentAssertions;
using Identity.Domain.Common;
using Identity.Domain.Sessions;
using Identity.Domain.Tenants;
using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;
using static Identity.UnitTests.Domain.DomainTestData;

namespace Identity.UnitTests.Domain;

public class RefreshTokenTests
{
    private static RefreshToken Issue() =>
        RefreshToken.IssueNew(UserId.New(), "hash-1", Now, TimeSpan.FromDays(14), "10.0.0.1", "tests");

    [Fact]
    public void Rotate_revokes_current_and_keeps_family_and_original_expiry()
    {
        var current = Issue();

        var next = current.Rotate("hash-2", Now.AddHours(1), null, null);

        current.IsActive(Now.AddHours(1)).Should().BeFalse();
        current.RevokedReason.Should().Be(RevocationReason.Rotated);
        current.ReplacedById.Should().Be(next.Id);
        current.IsReuseOfRotatedToken.Should().BeTrue();

        next.FamilyId.Should().Be(current.FamilyId);
        next.ExpiresAt.Should().Be(current.ExpiresAt, "refreshing must not extend the session");
        next.IsActive(Now.AddHours(1)).Should().BeTrue();
    }

    [Fact]
    public void Revoked_or_expired_token_cannot_be_rotated()
    {
        var revoked = Issue();
        revoked.Revoke(RevocationReason.Logout, Now);
        FluentActions.Invoking(() => revoked.Rotate("hash-2", Now, null, null)).Should().Throw<DomainException>();

        var expired = Issue();
        FluentActions.Invoking(() => expired.Rotate("hash-2", Now.AddDays(15), null, null)).Should().Throw<DomainException>();
    }

    [Fact]
    public void Logout_is_not_mistaken_for_reuse()
    {
        var token = Issue();
        token.Revoke(RevocationReason.Logout, Now);

        token.IsReuseOfRotatedToken.Should().BeFalse();
    }

    [Fact]
    public void Long_user_agent_is_truncated() =>
        RefreshToken.IssueNew(UserId.New(), "h", Now, TimeSpan.FromDays(1), null, new string('x', 2000))
            .UserAgent!.Length.Should().Be(RefreshToken.UserAgentMaxLength);
}

public class VerificationTokenTests
{
    private static VerificationToken Issue(VerificationPurpose purpose = VerificationPurpose.PasswordReset) =>
        VerificationToken.Issue(UserId.New(), purpose, "hash", Now, TimeSpan.FromHours(1));

    [Fact]
    public void Token_can_be_consumed_only_once()
    {
        var token = Issue();

        token.Consume(VerificationPurpose.PasswordReset, Now.AddMinutes(5));

        FluentActions.Invoking(() => token.Consume(VerificationPurpose.PasswordReset, Now.AddMinutes(6)))
            .Should().Throw<DomainException>();
    }

    [Fact]
    public void Expired_token_cannot_be_consumed() =>
        FluentActions.Invoking(() => Issue().Consume(VerificationPurpose.PasswordReset, Now.AddHours(2)))
            .Should().Throw<DomainException>();

    [Fact]
    public void Token_for_another_purpose_cannot_be_consumed() =>
        FluentActions.Invoking(() => Issue(VerificationPurpose.EmailVerification).Consume(VerificationPurpose.PasswordReset, Now))
            .Should().Throw<DomainException>();

    [Fact]
    public void Invalidated_token_is_no_longer_usable()
    {
        var token = Issue();

        token.Invalidate(Now);

        token.IsUsable(Now).Should().BeFalse();
    }
}

public class PasswordPolicyTests
{
    [Theory]
    [InlineData("short")]
    [InlineData("            ")]
    public void Too_short_or_blank_password_is_rejected(string password) =>
        FluentActions.Invoking(() => TenantSettings.Default.EnsurePasswordAllowed(password))
            .Should().Throw<DomainException>();

    [Fact]
    public void Password_longer_than_max_is_rejected() =>
        FluentActions.Invoking(() => TenantSettings.Default.EnsurePasswordAllowed(new string('a', TenantSettings.PasswordMaxLength + 1)))
            .Should().Throw<DomainException>().Which.Code.Should().Be("user.password_too_long");

    [Fact]
    public void Password_meeting_tenant_minimum_is_accepted() =>
        FluentActions.Invoking(() => new TenantSettings { PasswordMinLength = 10 }.EnsurePasswordAllowed("ten-chars!"))
            .Should().NotThrow();
}
