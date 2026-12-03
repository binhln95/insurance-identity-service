using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Diagnostics.GetServerTime;

public sealed class GetServerTimeQueryHandler(IDateTimeProvider dateTimeProvider)
    : IQueryHandler<GetServerTimeQuery, DateTime>
{
    public Task<DateTime> Handle(GetServerTimeQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(dateTimeProvider.UtcNow);
}
