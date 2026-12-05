using FluentAssertions;
using Identity.Domain.Common;
using Identity.Domain.Permissions;
using Identity.Domain.Tenants;
using Identity.Domain.Users;

namespace Identity.UnitTests.Domain;

public class ValueObjectTests
{
    [Fact]
    public void Email_is_trimmed_and_lowercased() =>
        Email.Create("  Jane.Doe@ACME.com ").Value.Should().Be("jane.doe@acme.com");

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("jane@localhost")]
    [InlineData("Jane <jane@acme.com>")]
    public void Email_rejects_invalid_values(string value) =>
        FluentActions.Invoking(() => Email.Create(value))
            .Should().Throw<DomainException>().Which.Code.Should().Be("user.email_invalid");

    [Fact]
    public void Emails_with_same_value_are_equal() =>
        Email.Create("a@b.com").Should().Be(Email.Create("A@B.COM"));

    [Theory]
    [InlineData("acme")]
    [InlineData("acme-insurance-2")]
    public void TenantCode_accepts_slugs(string value) =>
        TenantCode.Create(value).Value.Should().Be(value);

    [Theory]
    [InlineData("a")]
    [InlineData("-acme")]
    [InlineData("acme_insurance")]
    [InlineData("acme insurance")]
    public void TenantCode_rejects_invalid_values(string value) =>
        FluentActions.Invoking(() => TenantCode.Create(value)).Should().Throw<DomainException>();

    [Fact]
    public void PermissionCode_splits_resource_and_action()
    {
        var code = PermissionCode.Create("Claim:Approve");

        code.Value.Should().Be("claim:approve");
        code.Resource.Should().Be("claim");
        code.Action.Should().Be("approve");
    }

    [Theory]
    [InlineData("claim")]
    [InlineData("claim:")]
    [InlineData(":approve")]
    [InlineData("claim:approve:all")]
    public void PermissionCode_rejects_invalid_values(string value) =>
        FluentActions.Invoking(() => PermissionCode.Create(value)).Should().Throw<DomainException>();

    [Fact]
    public void Uuid7_is_version_7_and_time_ordered()
    {
        var earlier = Uuid7.NewGuid(DateTimeOffset.UtcNow.AddSeconds(-1));
        var later = Uuid7.NewGuid();

        later.ToString()[14].Should().Be('7');
        string.CompareOrdinal(earlier.ToString(), later.ToString()).Should().BeNegative();
    }
}
