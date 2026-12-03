using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Diagnostics.Ping;

public sealed record PingQuery(string Message) : IQuery<PingResponse>;

public sealed record PingResponse(string Reply);
