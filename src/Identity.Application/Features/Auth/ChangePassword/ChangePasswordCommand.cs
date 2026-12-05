using Identity.Application.Common.Messaging;

namespace Identity.Application.Features.Auth.ChangePassword;

/// <summary>Changes the signed-in user's password. Every session ends; the client must sign in again.</summary>
public sealed record ChangePasswordCommand(string CurrentPassword, string NewPassword) : ICommand<bool>;
