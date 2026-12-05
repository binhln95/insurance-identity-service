using FluentAssertions;
using Identity.Domain.ApiClients;
using Identity.Domain.Common;
using Identity.Domain.Permissions;
using static Identity.UnitTests.Domain.DomainTestData;

namespace Identity.UnitTests.Domain;

public class ApiClientTests
{
    private static ApiClient Register(string clientId = "policy-service", DateTime? secretExpiresAt = null) =>
        ApiClient.Register(
            tenantId: null,
            clientId,
            "Policy service",
            "secret-hash",
            [PermissionCode.Create("user:read"), PermissionCode.Create("claim:read"), PermissionCode.Create("user:read")],
            secretExpiresAt,
            Now);

    [Fact]
    public void Scopes_are_distinct_and_sorted() =>
        Register().Scopes.Should().Equal("claim:read", "user:read");

    [Fact]
    public void Client_id_with_spaces_is_rejected() =>
        FluentActions.Invoking(() => Register("policy service"))
            .Should().Throw<DomainException>().Which.Code.Should().Be("api_client.client_id_invalid");

    [Fact]
    public void Expired_secret_or_disabled_client_cannot_authenticate()
    {
        Register(secretExpiresAt: Now.AddDays(-1)).CanAuthenticate(Now).Should().BeFalse();

        var client = Register();
        client.CanAuthenticate(Now).Should().BeTrue();
        client.Disable(Now);
        client.CanAuthenticate(Now).Should().BeFalse();
    }
}
