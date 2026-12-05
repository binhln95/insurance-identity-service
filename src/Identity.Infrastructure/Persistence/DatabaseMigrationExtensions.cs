using Identity.Application.Common.Interfaces;
using Identity.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Infrastructure.Persistence;

public static class DatabaseMigrationExtensions
{
    public const string DemoTenantCode = "demo";

    /// <summary>Applies pending EF Core migrations. Intended for local/dev environments.</summary>
    public static async Task MigrateIdentityDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
    }

    /// <summary>
    /// Creates a "demo" insurer tenant if missing, so register/login can be tried locally
    /// before tenant administration exists. Never enable outside development.
    /// </summary>
    public static async Task SeedDevelopmentDataAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();

        var code = TenantCode.Create(DemoTenantCode);
        if (await db.Tenants.AnyAsync(t => t.Code == code, cancellationToken))
        {
            return;
        }

        db.Tenants.Add(Tenant.Create(code, "Demo Insurance", TenantType.Insurer, clock.UtcNow));
        await db.SaveChangesAsync(cancellationToken);
    }
}
