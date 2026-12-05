using HotChocolate.Authorization;
using Identity.Api.GraphQL.Types;
using Identity.Application.Features.Auth.ChangePassword;
using Identity.Application.Features.Auth.ForgotPassword;
using Identity.Application.Features.Auth.Login;
using Identity.Application.Features.Auth.Logout;
using Identity.Application.Features.Auth.LogoutAll;
using Identity.Application.Features.Auth.RefreshSession;
using Identity.Application.Features.Auth.Register;
using Identity.Application.Features.Auth.ResendVerificationEmail;
using Identity.Application.Features.Auth.ResetPassword;
using Identity.Application.Features.Auth.VerifyEmail;
using MediatR;

namespace Identity.Api.GraphQL;

/// <summary>Authentication: sign-up, sign-in, sessions and passwords.</summary>
public sealed partial class Mutation
{
    /// <summary>Creates a customer account. A verification email is sent; sign-in is possible after verifying.</summary>
    public async Task<RegisterPayload> Register(RegisterInput input, [Service] ISender sender, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RegisterCommand(input.TenantCode, input.Email, input.Password, input.DisplayName), cancellationToken);
        return new RegisterPayload(result.UserId, result.EmailVerificationRequired);
    }

    /// <summary>Confirms the email address with the token from the verification email.</summary>
    public Task<bool> VerifyEmail(VerifyEmailInput input, [Service] ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new VerifyEmailCommand(input.Token), cancellationToken);

    /// <summary>Sends a new verification email. Always returns true.</summary>
    public Task<bool> ResendVerificationEmail(ResendVerificationEmailInput input, [Service] ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new ResendVerificationEmailCommand(input.TenantCode, input.Email), cancellationToken);

    /// <summary>Signs in with email and password and starts a session.</summary>
    public async Task<AuthPayload> Login(LoginInput input, [Service] ISender sender, CancellationToken cancellationToken) =>
        AuthPayload.From(await sender.Send(new LoginCommand(input.TenantCode, input.Email, input.Password), cancellationToken));

    /// <summary>Exchanges a refresh token for new tokens. The old refresh token stops working.</summary>
    public async Task<AuthPayload> RefreshToken(RefreshTokenInput input, [Service] ISender sender, CancellationToken cancellationToken) =>
        AuthPayload.From(await sender.Send(new RefreshSessionCommand(input.RefreshToken), cancellationToken));

    /// <summary>Ends the session of this refresh token. Always returns true.</summary>
    public Task<bool> Logout(LogoutInput input, [Service] ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new LogoutCommand(input.RefreshToken), cancellationToken);

    /// <summary>Ends every session of the signed-in user.</summary>
    [Authorize]
    public Task<bool> LogoutAll([Service] ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new LogoutAllCommand(), cancellationToken);

    /// <summary>Emails a password-reset link. Always returns true.</summary>
    public Task<bool> ForgotPassword(ForgotPasswordInput input, [Service] ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new ForgotPasswordCommand(input.TenantCode, input.Email), cancellationToken);

    /// <summary>Sets a new password with the token from the reset email, and signs out everywhere.</summary>
    public Task<bool> ResetPassword(ResetPasswordInput input, [Service] ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new ResetPasswordCommand(input.Token, input.NewPassword), cancellationToken);

    /// <summary>Changes the signed-in user's password, and signs out everywhere.</summary>
    [Authorize]
    public Task<bool> ChangePassword(ChangePasswordInput input, [Service] ISender sender, CancellationToken cancellationToken) =>
        sender.Send(new ChangePasswordCommand(input.CurrentPassword, input.NewPassword), cancellationToken);
}
