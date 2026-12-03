using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Diagnostics.Ping;

public sealed class PingQueryHandler : IQueryHandler<PingQuery, PingResponse>
{
    public Task<PingResponse> Handle(PingQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new PingResponse($"pong: {request.Message}"));
}
