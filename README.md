# insurance-identity-service

Identity service for the Insurance Platform, built on **.NET 8** with **Clean Architecture**.

## Project structure

```
insurance-identity-service/
├── src/
│   ├── Identity.Api/             # Presentation: GraphQL schema (Hot Chocolate), Program.cs (composition root)
│   ├── Identity.Application/     # Use cases, DTOs, interfaces (ports) for infrastructure
│   ├── Identity.Domain/          # Entities, aggregates, value objects, domain events (no dependencies)
│   └── Identity.Infrastructure/  # Implementations: persistence, external services, auth providers
├── tests/
│   ├── Identity.UnitTests/       # Domain + Application tests
│   └── Identity.IntegrationTests/# API tests via WebApplicationFactory
├── Directory.Build.props         # Shared MSBuild settings (net8.0, nullable, implicit usings)
├── global.json                   # Pins the .NET SDK
├── Identity.sln
├── Dockerfile
└── docker-compose.yml
```

### Dependency rule

```
Api ──► Application ──► Domain
 │           ▲
 └──► Infrastructure
```

- `Domain` references nothing.
- `Application` references only `Domain`, and defines interfaces that `Infrastructure` implements.
- `Api` wires everything together through `AddApplication()` and `AddInfrastructure()`.
- These rules are enforced by `tests/Identity.UnitTests/Architecture/LayerDependencyTests.cs`.

### Request flow (CQRS with MediatR)

```
GraphQL resolver ──► ISender.Send(query/command)
                       └─► LoggingBehavior ─► ValidationBehavior ─► Handler ─► Domain / ports
```

Layout inside each layer:

```
Identity.Domain/
└── Common/                 # Entity, AggregateRoot, IDomainEvent
Identity.Application/
├── Common/
│   ├── Behaviors/          # MediatR pipeline: logging, validation
│   ├── Exceptions/         # ValidationException, ...
│   ├── Interfaces/         # Ports implemented by Infrastructure (IDateTimeProvider, ...)
│   └── Messaging/          # ICommand / IQuery / handler abstractions
└── Features/<Area>/<UseCase>/
    ├── <UseCase>Query.cs | <UseCase>Command.cs
    ├── <UseCase>QueryHandler.cs
    └── <UseCase>QueryValidator.cs
Identity.Infrastructure/
└── Services/               # Implementations of Application ports
Identity.Api/
└── GraphQL/                # Query / Mutation types, error filters
```

### Adding a use case

1. Create `Features/<Area>/<UseCase>/` in `Identity.Application` with a request (`IQuery<T>` or `ICommand<T>`), a sealed handler and, if needed, an `AbstractValidator<T>`. Handlers and validators are registered automatically.
2. Expose it from a GraphQL resolver in `Identity.Api/GraphQL` by sending the request through `ISender`.
3. Validation failures surface as GraphQL errors with `extensions.code = "VALIDATION_ERROR"`.

> MediatR is pinned to **12.5.0**, the last Apache-2.0 release. Versions 13+ require a commercial licence key.

## Getting started

Requirements: .NET 8 SDK, Docker.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Identity.Api      # http://localhost:5007/graphql/
```

### GraphQL

The API is exposed via GraphQL ([Hot Chocolate](https://chillicream.com/docs/hotchocolate)) at `/graphql`.

- Open `http://localhost:5007/graphql/` in a browser for the Nitro IDE (schema explorer + query editor).
- Schema types live in `src/Identity.Api/GraphQL/` and are registered in `AddGraphQLApi()`.

```bash
curl -X POST http://localhost:5007/graphql \
  -H 'Content-Type: application/json' \
  -d '{"query":"{ ping(message: \"hello\") serverTime }"}'
```

### Docker

```bash
docker compose up --build                  # API on http://localhost:5007, Postgres on 5432
```

Health check: `GET /health`
