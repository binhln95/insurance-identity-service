using FluentValidation;

namespace Identity.Application.Features.Diagnostics.Ping;

public sealed class PingQueryValidator : AbstractValidator<PingQuery>
{
    public const int MaxMessageLength = 100;

    public PingQueryValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty()
            .MaximumLength(MaxMessageLength);
    }
}
