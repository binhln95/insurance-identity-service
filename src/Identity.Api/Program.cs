using Identity.Api.GraphQL;
using Identity.Application;
using Identity.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddGraphQLApi(builder.Environment);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapGraphQL(); // POST /graphql; GET /graphql opens the Nitro IDE in a browser
app.MapHealthChecks("/health");

app.Run();

// Exposed for WebApplicationFactory in integration tests.
public partial class Program;
