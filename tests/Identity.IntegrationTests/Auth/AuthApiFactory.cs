using System.Collections.Concurrent;
using Identity.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;

namespace Identity.IntegrationTests.Auth;

/// <summary>
/// The real API (GraphQL, MediatR, EF Core, JWT) against a throwaway Postgres container.
/// Migrations run and the "demo" tenant is seeded at startup; emails are captured instead of logged.
/// </summary>
public sealed class AuthApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine").Build();

    public CapturingEmailSender Emails { get; } = new();

    public Task InitializeAsync() => _postgres.StartAsync();

    public new Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:IdentityDb", _postgres.GetConnectionString());
        builder.UseSetting("Database:ApplyMigrationsOnStartup", "true");
        builder.UseSetting("Database:SeedDevelopmentData", "true");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<IEmailSender>(Emails);
        });
    }
}

public sealed class CapturingEmailSender : IEmailSender
{
    private readonly ConcurrentDictionary<string, string> _verification = new();
    private readonly ConcurrentDictionary<string, string> _reset = new();

    public Task SendEmailVerificationAsync(string email, string token, CancellationToken cancellationToken = default)
    {
        _verification[email] = token;
        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(string email, string token, CancellationToken cancellationToken = default)
    {
        _reset[email] = token;
        return Task.CompletedTask;
    }

    public string? VerificationTokenFor(string email) => _verification.GetValueOrDefault(email);

    public string? ResetTokenFor(string email) => _reset.GetValueOrDefault(email);
}
