using FluentAssertions;
using Identity.Application.Features.Diagnostics.Ping;

namespace Identity.UnitTests.Application.Diagnostics;

public class PingQueryTests
{
    [Fact]
    public async Task Handler_echoes_message()
    {
        var result = await new PingQueryHandler().Handle(new PingQuery("hi"), CancellationToken.None);

        result.Reply.Should().Be("pong: hi");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Validator_rejects_empty_message(string message)
    {
        new PingQueryValidator().Validate(new PingQuery(message)).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validator_rejects_too_long_message()
    {
        var message = new string('a', PingQueryValidator.MaxMessageLength + 1);

        new PingQueryValidator().Validate(new PingQuery(message)).IsValid.Should().BeFalse();
    }
}
