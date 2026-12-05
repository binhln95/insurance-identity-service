using Identity.Application.Common.Messaging;
using Identity.Application.Features.Auth.Common;

namespace Identity.Application.Features.Auth.Login;

public sealed record LoginCommand(string TenantCode, string Email, string Password) : ICommand<AuthResult>;
