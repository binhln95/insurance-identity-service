using FluentAssertions;

namespace Identity.IntegrationTests.Auth;

public class AuthFlowTests(AuthApiFactory factory) : IClassFixture<AuthApiFactory>
{
    private const string Tenant = "demo";
    private const string Password = "Correct-Horse-1";

    private readonly GraphQLClient _client = new(factory.CreateClient());

    private const string RegisterMutation = """
        mutation($input: RegisterInput!) { register(input: $input) { userId emailVerificationRequired } }
        """;

    private const string LoginMutation = """
        mutation($input: LoginInput!) {
          login(input: $input) { userId accessToken accessTokenExpiresAt refreshToken refreshTokenExpiresAt tokenType }
        }
        """;

    private const string RefreshMutation = """
        mutation($input: RefreshTokenInput!) { refreshToken(input: $input) { accessToken refreshToken } }
        """;

    private const string MeQuery = "{ me { id email tenantCode status emailVerified roles permissions } }";

    [Fact]
    public async Task Register_verify_login_and_read_me()
    {
        var email = NewEmail();

        var registered = await Register(email);
        registered.Data("register").GetProperty("emailVerificationRequired").GetBoolean().Should().BeTrue();

        (await Login(email, Password)).ErrorCode.Should().Be("EMAIL_NOT_VERIFIED");

        await VerifyEmail(email);
        var login = await Login(email, Password);
        login.HasErrors.Should().BeFalse(login.ToString());
        login.Data("login").GetProperty("tokenType").GetString().Should().Be("Bearer");

        var me = await _client.SendAsync(MeQuery, accessToken: AccessToken(login));
        me.HasErrors.Should().BeFalse(me.ToString());
        me.Data("me").GetProperty("email").GetString().Should().Be(email);
        me.Data("me").GetProperty("tenantCode").GetString().Should().Be(Tenant);
        me.Data("me").GetProperty("status").GetString().Should().Be("active");
    }

    [Fact]
    public async Task Registering_the_same_email_twice_is_rejected()
    {
        var email = NewEmail();
        await Register(email);

        (await Register(email)).ErrorCode.Should().Be("EMAIL_ALREADY_REGISTERED");
    }

    [Fact]
    public async Task Weak_password_is_rejected_by_tenant_policy()
    {
        var result = await _client.SendAsync(RegisterMutation, new { input = new { tenantCode = Tenant, email = NewEmail(), password = "short" } });

        result.ErrorCode.Should().Be("DOMAIN_ERROR");
    }

    [Fact]
    public async Task Me_requires_authentication()
    {
        var me = await _client.SendAsync(MeQuery);

        me.ErrorCode.Should().Be("AUTH_NOT_AUTHENTICATED");
    }

    [Fact]
    public async Task Unknown_account_and_wrong_password_return_the_same_error()
    {
        var email = await RegisterVerified();

        (await Login(email, "Wrong-Password-1")).ErrorCode.Should().Be("INVALID_CREDENTIALS");
        (await Login(NewEmail(), Password)).ErrorCode.Should().Be("INVALID_CREDENTIALS");
        (await LoginIn("no-such-tenant", email, Password)).ErrorCode.Should().Be("INVALID_CREDENTIALS");
    }

    [Fact]
    public async Task Account_locks_after_too_many_wrong_passwords()
    {
        var email = await RegisterVerified();

        for (var i = 0; i < 4; i++)
        {
            (await Login(email, "Wrong-Password-1")).ErrorCode.Should().Be("INVALID_CREDENTIALS");
        }

        (await Login(email, "Wrong-Password-1")).ErrorCode.Should().Be("ACCOUNT_LOCKED");
        (await Login(email, Password)).ErrorCode.Should().Be("ACCOUNT_LOCKED", "even the right password is refused while locked");
    }

    [Fact]
    public async Task Refresh_rotates_tokens_and_reuse_of_an_old_token_ends_the_session()
    {
        var email = await RegisterVerified();
        var first = RefreshToken(await Login(email, Password));

        var refreshed = await _client.SendAsync(RefreshMutation, new { input = new { refreshToken = first } });
        refreshed.HasErrors.Should().BeFalse(refreshed.ToString());
        var second = refreshed.Data("refreshToken").GetProperty("refreshToken").GetString()!;
        second.Should().NotBe(first);

        // Replaying the already-used token is treated as theft: it fails AND kills the newer token too.
        (await _client.SendAsync(RefreshMutation, new { input = new { refreshToken = first } })).ErrorCode.Should().Be("INVALID_REFRESH_TOKEN");
        (await _client.SendAsync(RefreshMutation, new { input = new { refreshToken = second } })).ErrorCode.Should().Be("INVALID_REFRESH_TOKEN");
    }

    [Fact]
    public async Task Logout_revokes_the_refresh_token()
    {
        var email = await RegisterVerified();
        var refresh = RefreshToken(await Login(email, Password));

        var logout = await _client.SendAsync("mutation($input: LogoutInput!) { logout(input: $input) }", new { input = new { refreshToken = refresh } });
        logout.Data("logout").GetBoolean().Should().BeTrue();

        (await _client.SendAsync(RefreshMutation, new { input = new { refreshToken = refresh } })).ErrorCode.Should().Be("INVALID_REFRESH_TOKEN");
    }

    [Fact]
    public async Task LogoutAll_ends_every_session()
    {
        var email = await RegisterVerified();
        var sessionA = await Login(email, Password);
        var sessionB = await Login(email, Password);

        var result = await _client.SendAsync("mutation { logoutAll }", accessToken: AccessToken(sessionA));
        result.Data("logoutAll").GetBoolean().Should().BeTrue();

        (await _client.SendAsync(RefreshMutation, new { input = new { refreshToken = RefreshToken(sessionB) } })).ErrorCode.Should().Be("INVALID_REFRESH_TOKEN");
    }

    [Fact]
    public async Task Forgot_and_reset_password_replaces_password_and_ends_sessions()
    {
        var email = await RegisterVerified();
        var oldSession = RefreshToken(await Login(email, Password));

        var forgot = await _client.SendAsync(
            "mutation($input: ForgotPasswordInput!) { forgotPassword(input: $input) }",
            new { input = new { tenantCode = Tenant, email } });
        forgot.Data("forgotPassword").GetBoolean().Should().BeTrue();

        var token = factory.Emails.ResetTokenFor(email);
        token.Should().NotBeNull();

        var reset = await _client.SendAsync(
            "mutation($input: ResetPasswordInput!) { resetPassword(input: $input) }",
            new { input = new { token, newPassword = "Brand-New-Pass-2" } });
        reset.HasErrors.Should().BeFalse(reset.ToString());

        (await Login(email, Password)).ErrorCode.Should().Be("INVALID_CREDENTIALS");
        (await Login(email, "Brand-New-Pass-2")).HasErrors.Should().BeFalse();
        (await _client.SendAsync(RefreshMutation, new { input = new { refreshToken = oldSession } })).ErrorCode.Should().Be("INVALID_REFRESH_TOKEN");

        // A reset link works once.
        (await _client.SendAsync(
            "mutation($input: ResetPasswordInput!) { resetPassword(input: $input) }",
            new { input = new { token, newPassword = "Another-Pass-3" } })).ErrorCode.Should().Be("INVALID_TOKEN");
    }

    [Fact]
    public async Task Forgot_password_for_unknown_email_still_succeeds_without_sending()
    {
        var email = NewEmail();

        var result = await _client.SendAsync(
            "mutation($input: ForgotPasswordInput!) { forgotPassword(input: $input) }",
            new { input = new { tenantCode = Tenant, email } });

        result.Data("forgotPassword").GetBoolean().Should().BeTrue();
        factory.Emails.ResetTokenFor(email).Should().BeNull();
    }

    [Fact]
    public async Task Change_password_requires_the_current_password()
    {
        var email = await RegisterVerified();
        var access = AccessToken(await Login(email, Password));
        const string change = "mutation($input: ChangePasswordInput!) { changePassword(input: $input) }";

        (await _client.SendAsync(change, new { input = new { currentPassword = "Wrong-Password-1", newPassword = "Brand-New-Pass-2" } }, access))
            .ErrorCode.Should().Be("INVALID_CREDENTIALS");

        (await _client.SendAsync(change, new { input = new { currentPassword = Password, newPassword = "Brand-New-Pass-2" } }, access))
            .Data("changePassword").GetBoolean().Should().BeTrue();

        (await Login(email, "Brand-New-Pass-2")).HasErrors.Should().BeFalse();
    }

    private static string NewEmail() => $"user-{Guid.NewGuid():N}@example.com";

    private Task<GraphQLResult> Register(string email) =>
        _client.SendAsync(RegisterMutation, new { input = new { tenantCode = Tenant, email, password = Password, displayName = "Test User" } });

    private async Task VerifyEmail(string email)
    {
        var token = factory.Emails.VerificationTokenFor(email);
        token.Should().NotBeNull("registration sends a verification email");

        var result = await _client.SendAsync("mutation($input: VerifyEmailInput!) { verifyEmail(input: $input) }", new { input = new { token } });
        result.Data("verifyEmail").GetBoolean().Should().BeTrue();
    }

    private async Task<string> RegisterVerified()
    {
        var email = NewEmail();
        var registered = await Register(email);
        registered.HasErrors.Should().BeFalse(registered.ToString());
        await VerifyEmail(email);
        return email;
    }

    private Task<GraphQLResult> Login(string email, string password) => LoginIn(Tenant, email, password);

    private Task<GraphQLResult> LoginIn(string tenant, string email, string password) =>
        _client.SendAsync(LoginMutation, new { input = new { tenantCode = tenant, email, password } });

    private static string AccessToken(GraphQLResult login) => login.Data("login").GetProperty("accessToken").GetString()!;

    private static string RefreshToken(GraphQLResult login) => login.Data("login").GetProperty("refreshToken").GetString()!;
}
