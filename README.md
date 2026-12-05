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
│   └── Identity.IntegrationTests/# API tests (WebApplicationFactory) + persistence tests (Testcontainers)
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
├── Common/                 # Entity, AggregateRoot, DomainEvent, DomainException, Uuid7
└── <Aggregate>/            # Tenants, Users, Roles, Permissions, ApiClients:
                            #   root + children, typed id, value objects, events, repository interface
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
├── Persistence/            # IdentityDbContext (unit of work), EF configurations, converters,
│                           #   repositories, outbox, audit, migrations
└── Services/               # Implementations of Application ports
Identity.Api/
└── GraphQL/                # Query / Mutation types, error filters
```

### Adding a use case

1. Create `Features/<Area>/<UseCase>/` in `Identity.Application` with a request (`IQuery<T>` or `ICommand<T>`), a sealed handler and, if needed, an `AbstractValidator<T>`. Handlers and validators are registered automatically.
2. Expose it from a GraphQL resolver in `Identity.Api/GraphQL` by sending the request through `ISender`.
3. Validation failures surface as GraphQL errors with `extensions.code = "VALIDATION_ERROR"`.

> MediatR is pinned to **12.5.0**, the last Apache-2.0 release. Versions 13+ require a commercial licence key.

## Domain model (DDD)

Each aggregate is a consistency boundary: it is loaded and saved as a whole through its repository, its children are changed only through methods on the root, and other aggregates are referenced **by id only**.

| Aggregate root | Children | Key rules (invariants) |
|---|---|---|
| `Tenant` | — | `Code` is a unique slug. The platform tenant cannot be suspended. `Settings` (password, lockout, MFA policy) is a value object, validated as a whole. |
| `User` | `UserRole` | Registers only into an active tenant; starts `Pending` until the email is verified. Locks after the tenant's failed-login limit. Can only receive a system role or a role of its own tenant. Every credential or role change rotates `SecurityStamp` (carried in access tokens as `sstamp`). `Delete` anonymises personal data (right to erasure) and keeps only the id. |
| `Role` | `RolePermission` | `TenantId = null` means a system role, shared by all tenants and read-only. `Code` (UPPER_SNAKE_CASE, e.g. `CLAIMS_OFFICER`) is the stable identifier, unique per tenant; `Name` is the display name. `SetPermissions` raises one event with the granted and revoked difference. |
| `Permission` | — | Reference data in `resource:action` form. The permissions, the 10 system roles and their mapping (RBAC Catalog v1) are seeded by migration from `Persistence/Seed/RbacCatalog.cs`. |
| `ApiClient` | — | Machine-to-machine client. Scopes are permission codes. Cannot authenticate when disabled or when its secret has expired. |
| `RefreshToken` | — | One token of a sign-in session; only its SHA-256 hash is stored. `Rotate` revokes it and issues the next token in the same `FamilyId`, keeping the original expiry (refreshing never extends a session). A rotated token presented again marks the family as stolen. |
| `VerificationToken` | — | Single-use email token (`EmailVerification`, `PasswordReset`); hash only. Can be consumed once, before expiry, for its own purpose. Issuing a new one voids the previous one. |

Building blocks:

- **Strongly-typed ids** (`UserId`, `TenantId`, …) are UUIDv7 (`Uuid7.NewGuid()`), so new rows append to the end of indexes.
- **Value objects**: `Email`, `TenantCode`, `PermissionCode`, `TenantSettings`. They validate on creation, so an invalid instance cannot exist.
- **Domain events** (e.g. `UserRegisteredDomainEvent`, `UserRoleAssignedDomainEvent`) are collected on the root.
- **Rule violations** throw `DomainException` with a stable `Code`. The API returns it as a GraphQL error with `extensions.code = "DOMAIN_ERROR"` and `extensions.reason = <code>`.
- **Time** is passed in (`DateTime utcNow`), never read inside the domain, which keeps the domain deterministic in tests.

## Database

PostgreSQL 16, schema `identity`, snake_case names. The database is built only by EF Core migrations in `src/Identity.Infrastructure/Persistence/Migrations`.

```
tenants ─┬─< users ─┬─< user_roles >── roles ──< role_permissions >── permissions
         │          ├─< refresh_tokens        (family_id groups one sign-in session)
         │          └─< verification_tokens   (email verification, password reset)
         ├─< roles            (tenant_id NULL = system role)
         └─< api_clients      (tenant_id NULL = internal service)
audit_events      append-only, partitioned by month on occurred_at, no FKs
outbox_messages   domain events waiting to be published
```

How the code maps onto the tables:

- **Aggregate roots** get three shadow columns that are kept out of the domain model:
  - `created_at`
  - `updated_at`
  - `version`, the optimistic-concurrency token. It is bumped on every save that changes the aggregate, including a change only to a child row (e.g. granting a permission to a role). Two concurrent edits of the same aggregate therefore fail with `DbUpdateConcurrencyException`.
- **Enums** are stored as snake_case `text` (e.g. `reuse_detected`) with `CHECK` constraints. **Emails** are `citext`, so they compare case-insensitively.
- **`users`**:
  - Email is unique per tenant among non-deleted users (partial unique index).
  - Deleted users are hidden by a global query filter. Use `IgnoreQueryFilters()` to see them.
- **Transactional outbox**: `IdentityDbContext.SaveChangesAsync` writes each raised domain event to `outbox_messages` in the same transaction as the change. *No publisher yet:* a background worker that sends these rows to the message broker still needs to be added.
- **`audit_events`** is created with raw SQL in the migration, because EF Core cannot create partitioned tables. Rows go to a `DEFAULT` partition until monthly partitions are created (scheduled job or `pg_partman`). The auth use cases write to it through `IAuditLog`, in the same transaction as the change: `login_succeeded`, `login_failed`, `user_locked_out`, `token_reuse_detected`, `password_reset`, and so on.

### Running the database

```bash
docker compose up -d identity-db           # Postgres on localhost:5432 (postgres/postgres, db "identity")
dotnet tool restore                        # installs dotnet-ef from .config/dotnet-tools.json
dotnet ef database update -p src/Identity.Infrastructure -s src/Identity.Api
```

- **F5 in VS Code** and `docker compose up` apply pending migrations at startup (`Database__ApplyMigrationsOnStartup=true`). This is off by default: in production, run migrations as a deploy step.
- **Adding a migration** after changing the model:

  ```bash
  dotnet ef migrations add <Name> -p src/Identity.Infrastructure -s src/Identity.Api -o Persistence/Migrations
  ```

- **Inspecting the data**:

  ```bash
  docker exec -it insurance-identity-db psql -U postgres -d identity -c '\dt identity.*'
  ```

- **Persistence tests** (`tests/Identity.IntegrationTests/Persistence`) start their own throwaway Postgres container through Testcontainers, so Docker must be running. They do not use the compose database.

## Getting started

Requirements: .NET 8 SDK, Docker.

```bash
dotnet restore
dotnet tool restore
docker compose up -d identity-db
dotnet ef database update -p src/Identity.Infrastructure -s src/Identity.Api
dotnet build
dotnet test                                # Docker must be running (Testcontainers)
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

## Authentication API

All operations are on `/graphql`. Tenants are identified by `tenantCode`. In development a `demo` tenant is seeded (`Database__SeedDevelopmentData=true`, set by F5 and docker-compose).

| Operation | Auth | What it does |
|---|---|---|
| `register(input: {tenantCode, email, password, displayName})` | — | Creates a **customer** account (status `pending`) and emails a verification token. Refused if the tenant disables self-registration. |
| `verifyEmail(input: {token})` | — | Activates the account. |
| `resendVerificationEmail(input: {tenantCode, email})` | — | Sends a new token, voiding the old one. Always returns `true`. |
| `login(input: {tenantCode, email, password})` | — | Returns `accessToken` (JWT, 15 min) and `refreshToken` (opaque, 14-day session). |
| `refreshToken(input: {refreshToken})` | — | Returns new tokens; the old refresh token stops working. Roles and permissions are re-read. |
| `logout(input: {refreshToken})` | — | Ends that session. Always returns `true`. |
| `logoutAll` | Bearer | Ends every session of the user. |
| `forgotPassword(input: {tenantCode, email})` | — | Emails a reset token (60 min). Always returns `true`. |
| `resetPassword(input: {token, newPassword})` | — | Sets the password, verifies the email, unlocks the account, ends every session. |
| `changePassword(input: {currentPassword, newPassword})` | Bearer | Sets the password and ends every session; the client signs in again. |
| `me` (query) | Bearer | Current user, tenant, roles and permissions. |

Send the access token as `Authorization: Bearer <accessToken>`.

**Access token claims:** `sub` (user id), `tenant_id`, `tenant` (code), `email`, `user_type`, `sstamp` (security stamp), `role[]` (role codes, e.g. `UNDERWRITER`), `permission[]`. Tokens are signed with HMAC-SHA256 (`Jwt:SigningKey`), with issuer `insurance-identity-service` and audience `insurance-platform`.

**Errors** come back in `errors[0].extensions.code`:

| Code | Meaning |
|---|---|
| `INVALID_CREDENTIALS` | Wrong email or password, unknown tenant, or unknown account. These are deliberately indistinguishable. |
| `ACCOUNT_LOCKED` | Too many failed attempts. `extensions.lockoutUntil` says until when. |
| `EMAIL_NOT_VERIFIED` | Password was correct but the email has not been verified. |
| `ACCOUNT_DISABLED` | The account was disabled. |
| `INVALID_REFRESH_TOKEN` | The refresh token is unknown, expired or revoked. Sign in again. |
| `INVALID_TOKEN` | The email link token is unknown, used or expired. |
| `EMAIL_ALREADY_REGISTERED` | Registration with an email already in use in this tenant. |
| `TENANT_NOT_FOUND`, `SELF_REGISTRATION_DISABLED` | Registration is not possible for this tenant. |
| `VALIDATION_ERROR` | Missing or malformed input. |
| `DOMAIN_ERROR` | A business rule was violated, e.g. `reason: user.password_too_short`. |
| `AUTH_NOT_AUTHENTICATED` | A Bearer-only operation was called without a valid access token. |

Security behaviour:

- **Passwords**: PBKDF2-SHA512 (ASP.NET Core Identity hasher). A hash with outdated parameters is upgraded on the next successful login.
- **No account enumeration**: unknown accounts get the same error, and take the same time (a dummy hash is checked). `forgotPassword` and `resendVerificationEmail` always return `true`.
- **Lockout**: after `TenantSettings.MaxFailedLoginAttempts` (default 5) wrong passwords, the account locks for `LockoutMinutes` (default 15).
- **Refresh token rotation with reuse detection**: if an already-used refresh token is presented again, the whole session family is revoked and `token_reuse_detected` is audited.
- **Revocation**: a password change or reset revokes every refresh token of the user. Issued access tokens stay valid until they expire (at most 15 minutes).

Configuration (`appsettings.json`):

- **`Jwt:Issuer`, `Jwt:Audience`, `Jwt:AccessTokenMinutes`**.
- **`Jwt:SigningKey`**: at least 32 characters. The development value is in `appsettings.Development.json`. Anywhere else, supply it as the `Jwt__SigningKey` environment variable from a secret store. The app refuses to start without it.
- **`Auth:RefreshTokenDays`, `Auth:EmailVerificationHours`, `Auth:PasswordResetMinutes`**.

Before production:

- **Emails are not sent.** `DevelopmentEmailSender` writes the token to the log as `[DEV EMAIL] ... Token: ...`. That is handy locally, but tokens in logs are credentials, so replace it with a real provider.
- **No rate limiting.** Add an ASP.NET Core rate limiter on `/graphql` for the login, register and forgot-password operations.
- **Client IP behind a proxy.** Enable `ForwardedHeaders` so the client IP stored in audit events and sessions is the real one, not the proxy's.

### Docker

```bash
docker compose up --build                  # API on http://localhost:5007, Postgres on 5432
```

Health check: `GET /health`
