using FluentValidation;
using Identity.Application.Features.Auth.Common;

namespace Identity.Application.Features.Auth.VerifyEmail;

public sealed class VerifyEmailCommandValidator : AbstractValidator<VerifyEmailCommand>
{
    public VerifyEmailCommandValidator() => RuleFor(x => x.Token).TokenRule();
}
