using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Identity.IntegrationTests.GraphQL;

public class QueryTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Ping_goes_through_mediatr_and_returns_reply()
    {
        using var json = await ExecuteAsync("""{ ping(message: "hello") }""");

        json.RootElement.GetProperty("data").GetProperty("ping").GetString().Should().Be("pong: hello");
    }

    [Fact]
    public async Task Ping_with_empty_message_returns_validation_error()
    {
        using var json = await ExecuteAsync("""{ ping(message: "") }""");

        var error = json.RootElement.GetProperty("errors")[0];
        error.GetProperty("extensions").GetProperty("code").GetString().Should().Be("VALIDATION_ERROR");
        error.GetProperty("extensions").GetProperty("errors")[0].GetProperty("property").GetString().Should().Be("Message");
    }

    [Fact]
    public async Task ServerTime_returns_a_value()
    {
        using var json = await ExecuteAsync("{ serverTime }");

        json.RootElement.GetProperty("data").GetProperty("serverTime").GetDateTime().Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    private async Task<JsonDocument> ExecuteAsync(string query)
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/graphql", new { query });
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }
}
