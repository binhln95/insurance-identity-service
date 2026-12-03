using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Diagnostics.GetServerTime;

public sealed record GetServerTimeQuery : IQuery<DateTime>;
