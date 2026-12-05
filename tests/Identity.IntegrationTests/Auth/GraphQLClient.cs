using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Identity.IntegrationTests.Auth;

internal sealed class GraphQLClient(HttpClient http)
{
    public async Task<GraphQLResult> SendAsync(string query, object? variables = null, string? accessToken = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/graphql")
        {
            Content = JsonContent.Create(new { query, variables }),
        };
        if (accessToken is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        using var response = await http.SendAsync(request);
        return new GraphQLResult(JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.Clone());
    }
}

internal sealed record GraphQLResult(JsonElement Root)
{
    public JsonElement Data(string field) => Root.GetProperty("data").GetProperty(field);

    public string? ErrorCode =>
        Root.TryGetProperty("errors", out var errors) && errors.GetArrayLength() > 0
        && errors[0].TryGetProperty("extensions", out var ext) && ext.TryGetProperty("code", out var code)
            ? code.GetString()
            : null;

    public bool HasErrors => Root.TryGetProperty("errors", out var e) && e.GetArrayLength() > 0;

    public override string ToString() => Root.ToString();
}
