using Identity.Api.Auth;
using Identity.Api.GraphQL;
using Identity.Application;
using Identity.Infrastructure;
using Identity.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddJwtAuthentication()
    .AddGraphQLApi(builder.Environment);

builder.Services.AddHealthChecks();

var app = builder.Build();

// Off by default; turned on for local runs (launch.json, docker-compose). Production runs migrations as a deploy step.
if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    await app.Services.MigrateIdentityDatabaseAsync();
}

// Creates the "demo" tenant so register/login can be tried locally. Development only.
if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Database:SeedDevelopmentData"))
{
    await app.Services.SeedDevelopmentDataAsync();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGraphQL(); // POST /graphql; GET /graphql opens the Nitro IDE in a browser
app.MapHealthChecks("/health");

app.Run();

// Exposed for WebApplicationFactory in integration tests.
public partial class Program;
