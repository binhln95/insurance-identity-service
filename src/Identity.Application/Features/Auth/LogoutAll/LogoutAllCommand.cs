using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Auth.LogoutAll;

/// <summary>Ends every session of the signed-in user (all devices).</summary>
public sealed record LogoutAllCommand : ICommand<bool>;
