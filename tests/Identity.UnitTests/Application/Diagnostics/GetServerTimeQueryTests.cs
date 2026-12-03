using FluentAssertions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Features.Diagnostics.GetServerTime;
using NSubstitute;

namespace Identity.UnitTests.Application.Diagnostics;

public class GetServerTimeQueryTests
{
    [Fact]
    public async Task Handler_returns_time_from_provider()
    {
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var provider = Substitute.For<IDateTimeProvider>();
        provider.UtcNow.Returns(now);

        var result = await new GetServerTimeQueryHandler(provider).Handle(new GetServerTimeQuery(), CancellationToken.None);

        result.Should().Be(now);
    }
}
