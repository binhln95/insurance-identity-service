using FluentAssertions;
using FluentValidation;
using Identity.Application.Common.Behaviors;
using Identity.Application.Features.Diagnostics.Ping;
using ValidationException = Identity.Application.Common.Exceptions.ValidationException;

namespace Identity.UnitTests.Application.Behaviors;

public class ValidationBehaviorTests
{
    private static readonly IValidator<PingQuery>[] Validators = [new PingQueryValidator()];

    [Fact]
    public async Task Invalid_request_throws_and_skips_handler()
    {
        var behavior = new ValidationBehavior<PingQuery, PingResponse>(Validators);
        var handlerCalled = false;

        var act = () => behavior.Handle(new PingQuery(""), _ =>
        {
            handlerCalled = true;
            return Task.FromResult(new PingResponse("x"));
        }, CancellationToken.None);

        var ex = await act.Should().ThrowAsync<ValidationException>();
        ex.Which.Errors.Should().ContainKey(nameof(PingQuery.Message));
        handlerCalled.Should().BeFalse();
    }

    [Fact]
    public async Task Valid_request_calls_handler()
    {
        var behavior = new ValidationBehavior<PingQuery, PingResponse>(Validators);

        var result = await behavior.Handle(new PingQuery("ok"), _ => Task.FromResult(new PingResponse("done")), CancellationToken.None);

        result.Reply.Should().Be("done");
    }
}
