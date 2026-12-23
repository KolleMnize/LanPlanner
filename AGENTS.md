# AGENTS.md

Binding rules for every agent working in this repository. If an issue contradicts this file, the issue wins for that package; say so in the PR.

Talk to the user in German (informal, du). Code, identifiers, commit messages and the files under `.claude/` are English. Everything under `docs/`, issues and PR descriptions are German.

## 1. Project and commands

LanPlanner is a web app for LAN parties: gamers propose, rate and vote on games before the event.

Stack: .NET 10, ASP.NET Core, EF Core + PostgreSQL, ErrorOr, MSTest (backend); Angular, Bootstrap + ng-bootstrap, Vitest (frontend); Podman Compose for local runs.

```text
backend/
  LanPlanner.slnx
  src/
    LanPlanner.Domain/          aggregates, value objects, errors, events, SharedKernel (interfaces)
    LanPlanner.Application/     handlers (Features/<Plural>/<UseCase>/), Actors, Events, Interfaces
    LanPlanner.Infrastructure/  EF Core (Persistence/), repositories, EfUnitOfWork, Migrations
    LanPlanner.Api/             controllers, authentication, Program.cs
  tests/
    LanPlanner.Domain.Tests/
    LanPlanner.Application.Tests/   Fakes/, TestData/, FeaturesTests/…
    LanPlanner.Infrastructure.Tests/
frontend/LanPlanner/            Angular app
docs/                           German docs, decisions of the finished phases: docs/plan/
```

Commands (backend from the repo root):

```bash
dotnet build backend/LanPlanner.slnx
dotnet test backend/LanPlanner.slnx

# OpenAPI: every backend build writes backend/src/LanPlanner.Api/openapi.json (commit it).
# After changing endpoints or DTOs: build, then `yarn generate:api` in the frontend. Never edit src/app/api/ by hand.

# migrations: run inside backend/
dotnet tool restore
dotnet ef migrations add <Name> --project src/LanPlanner.Infrastructure --startup-project src/LanPlanner.Api
dotnet ef migrations has-pending-model-changes --project src/LanPlanner.Infrastructure --startup-project src/LanPlanner.Api

# local database (repo root): starts db and runs the migrator once
podman compose up -d migrate   # compose.override.yaml is loaded automatically

# frontend: run inside frontend/LanPlanner/
yarn install && yarn build && yarn test   # Vitest, single run, no browser
yarn generate:api                         # API client from backend/src/LanPlanner.Api/openapi.json
yarn lint && yarn format:check
```

Setup, ports and tokens: `docs/umgebung-einrichten.md`. Debugging and manual tests: `docs/debuggen-und-manuelle-tests.md`. CI (`.github/workflows/ci.yml`) runs the same build, test, lint and format commands on every PR. It also regenerates `openapi.json` and `src/app/api/` and fails if they differ from the commit.

## 2. Architecture

- Layers: Api → Application → Domain, Infrastructure → Application → Domain. Domain references nothing; Application references neither Api nor Infrastructure. Infrastructure uses Application only to implement read-query interfaces (e.g. `IGameCatalogQuery`).
- Interfaces for persistence and events live in `Domain/SharedKernel` (`IBaseRepository`, `IUnitOfWork`, `IDomainEventDispatcher`, `IDomainEventHandler<T>`). `ICurrentUser` and `IActorProvider` live in Application. Implementations live outside the layer that owns the interface.
- State-based persistence, no event sourcing. Aggregates collect events via `Raise`.
- `EfUnitOfWork.SaveChanges` collects events of tracked aggregates, saves, clears the events, then dispatches them sequentially via `DomainEventDispatcher`. All handlers per event (`GetServices`). An exception in an event handler is logged; the remaining handlers still run and the command still reports success.
- Issues and decisions: the issue is the source of truth for its package; order and milestones: see `docs/plan/README.md`. Decisions and assumptions in `docs/plan/phase5.md` and `docs/plan/phase6.md` (sections "Entscheidungen" and "Annahmen") stay valid unless an issue explicitly changes them. Do not contradict them; if you must, stop and ask.

## 3. Naming

Glossary (German → code):

| German | Code |
|---|---|
| Gamer | `User` |
| Spiel | `Game` |
| Spielmodus | `GameMode` |
| Bewertung | `Rating` |
| Spieleranzahl | `MaxPlayers` |
| Nicht mehr vorhanden | `Unavailable` |
| Veranstaltung | `LanParty` |

- Folders and namespaces are plural: `Games`, `LanParties`, `Features/Games/CreateGame`.
- File names use a dotted role suffix: `Game.Aggregate.cs`, `Game.Errors.cs`, `GameName.ValueObject.cs`, `GameMode.Entity.cs`, `IGame.Repository.cs`, `CreateGame.Command.cs`, `CreateGame.CommandResult.cs`, `CreateGame.Handler.cs`, `User.Configuration.cs`, `User.Repository.cs`.
- Tests: method names `Method_Situation_Result` (e.g. `Handle_ActorNotRegistered_ReturnsActorNotRegistered`). Test folders mirror the source with a `Tests` suffix (`FeaturesTests/GamesTests/CreateGame.Handler.Tests.cs`).

## 4. Error convention

- ErrorOr for domain and application failures. Exceptions only for programming errors and cancellation. Always let `OperationCanceledException` propagate.
- Pick the type by meaning: `Validation` 400, `Unauthorized` 401, `Forbidden` 403, `NotFound` 404, `Conflict` 409. `Unexpected` 500 for technical failures.
- Errors are defined centrally in `<Aggregate>Errors` (e.g. `GameErrors` in `Game.Errors.cs`). Code format `Aggregate.Condition` (`Game.NameAlreadyTaken`). Errors about the caller use the prefix `Actor…` (`User.ActorNotAuthenticated`, `User.ActorNotRegistered`).
- Check order in a handler:
  1. Rights (`IActorProvider.GetActor`)
  2. State (load aggregates)
  3. Inputs (value objects via `Create`)
  4. Input against state (e.g. name taken)
  5. Domain logic (aggregate method)
  6. `Create`/`Remove` on the repository
  7. `IUnitOfWork.SaveChanges`, **exactly once, at the end**
- Return the first failing result immediately (`if (x.IsError) return x.Errors;`). Reference: `backend/src/LanPlanner.Application/Features/Games/CreateGame/CreateGame.Handler.cs`.
- Repositories return `ErrorOr`. "Not found" is a `NotFound` error that the handler passes through or reinterprets. Repositories catch technical failures and return `Error.Unexpected`.
- Return types: commands without result `ErrorOr<Success>`, deletion `ErrorOr<Deleted>`. New IDs are returned as `Guid` in the command result.
- Checks across several aggregates (unique name, mode exists, admin) belong to the Application layer, not the Domain.
- Pass the `CancellationToken` to every async call.

## 5. Tests

- MSTest. Handler tests are `public async Task`. No `async void`, no `.Result`, no `.Wait()`.
- Fakes instead of a mocking framework (`backend/tests/LanPlanner.Application.Tests/Fakes/`):
  - `InMemory…Repository` with one settable error per method (`CreateError`, `GetByIdError`, `IsNameTakenError`)
  - `FakeUnitOfWork` (`SaveChangesCalls`, `ErrorToReturn`)
  - `FakeActorProvider` (`ActorToReturn`)
  - `FakeCurrentUser`
- Fakes follow the rule of the real implementation (e.g. compare names via `GameName.Normalized`).
- Test data comes from `…TestData` helpers and the fake's constructor: `new InMemoryGameRepository(GameTestData.CreateGame("Catan"))`. No hidden default data. Never prepare state by calling the handler under test.
- One pass-through test per repository call (fake returns an error → handler returns it).
- Every failure test also asserts that nothing was stored and `SaveChangesCalls == 0`.
- A test must turn red if the line its name describes is removed.

## 6. Persistence

- Value converters for IDs and value objects. `ValueGeneratedNever()` for all keys. Backing fields with `PropertyAccessMode.Field`.
- Tables `snake_case` (`users`, `game_modes`), columns PascalCase.
- Name migrations after the change (`AddGames`). Never rename a migration once it is on the server.
- **Only one open PR with a migration at a time** (label `migration`). Check `gh pr list --label migration` before creating one.
- New indexes are named `IX_<table>_<column>` (e.g. `IX_games_NameNormalized`). Unique-violation → domain error translation lives in `backend/src/LanPlanner.Infrastructure/Persistence/Errors/UniqueConstraintErrors.cs`, called from `EfUnitOfWork`.

## 7. Git

- One branch per issue, created from the current `main`: `feature/…`, `refactor/…`, `chore/…`.
- Small commits. Every session ends with green tests.
- Never push to `main`. Never `--force` on branches you did not create. PR description contains `Closes #<nr>`.
- Changelog: a package with a change a gamer notices in the UI adds the text from the issue section "Changelog" to `frontend/LanPlanner/src/app/features/home/changelog.ts`. Date is the expected merge date (`yyyy-MM-dd`); the merger adjusts it if the merge happens later. Same day: append the items to the existing entry. Newest entry first. Pure backend, test or docs packages get no entry.

## 8. Boundaries

- Change `backend/src/LanPlanner.Domain/**` and migrations only in packages that explicitly allow it.
- Make no domain decisions. Open points become a question to the user or a marked assumption in the PR.
- Change only the files the issue allows. If you need more, justify it in the PR.
- The Cloudflare tunnel and the Cloudflare dashboard are off-limits for development. Local runs never need them.
- Change `compose.homelab.yaml` only after agreeing with the repo owner. It is the server setup.

## 9. Known pitfalls

- `IServiceProvider.GetService` returns one handler; for events use `GetServices`.
- No parallelism (`Task.WhenAll`) for event handlers or on one `DbContext`.
- Do not wrap methods that cannot fail in `ErrorOr` (`GameId.New()` returns `GameId`).
- Fakes must mirror the rules of the real implementation (e.g. comparison via `GameName.Normalized`).
