using Identity.Application.Features.Diagnostics.GetServerTime;
using Identity.Application.Features.Diagnostics.Ping;
using MediatR;

namespace Identity.Api.GraphQL;

/// <summary>
/// GraphQL resolvers stay thin: map arguments to a MediatR request and send it.
/// Business logic lives in Identity.Application.
/// </summary>
public sealed partial class Query
{
    public async Task<string> Ping(
        string message,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(new PingQuery(message), cancellationToken);
        return response.Reply;
    }

    public Task<DateTime> ServerTime([Service] ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new GetServerTimeQuery(), cancellationToken);
}
