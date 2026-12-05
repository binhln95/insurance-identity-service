using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Auth.VerifyEmail;

public sealed record VerifyEmailCommand(string Token) : ICommand<bool>;
