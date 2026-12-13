# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

Distags is a collection of software for tagging levels of the game *Distance* (official and Steam Workshop levels) so they can be searched by tags. Users contribute tag changes through a Blazor web app; automated "AutoTaggers" also add/remove tags. Architecture overview: `docs/ArchitectureCommunicationCanvas.svg`.

Everything targets **.NET 11** (`net11.0`) except the two game mods (`src/Mod.*`), which are old-style .NET Framework 3.5 projects for BepInEx/Unity that reference DLLs in `../../../ModdingDependencies` (outside this repo) and won't build without them.

## Commands

```shell
# Build the solution (Mod.* projects fail without the external ModdingDependencies folder)
dotnet build Distags.slnx

# Run the API / web app / auto-taggers locally (launch profiles in each project's Properties/launchSettings.json)
dotnet run --project src/Distags.Api
dotnet run --project src/Distags.WebApp
dotnet run --project src/AutoTaggerCli -- LevelTypeAutoTagger GameModeAutoTagger   # no args = all AutoTaggers

# Apply migrations to the configured database (optional TargetMigration config value to migrate up/down to a specific one)
dotnet run --project src/Distags.Persistence.Migrator

# EF Core migrations (run from src/)
dotnet ef migrations add <MigrationName> --project Distags.Persistence.Migrations --startup-project Distags.Persistence.Migrator
dotnet ef migrations remove --project Distags.Persistence.Migrations --startup-project Distags.Persistence.Migrator

# Build all deployable docker images (the "jobs" profile adds the scraper / one-shot containers)
docker compose --profile jobs build
```

There is currently no test project in the solution.

Connection strings and API keys for local development come from .NET user secrets (Api, AutoTaggerCli, Migrator and SteamDataScraper have `UserSecretsId`). In containers, secrets are files under `infra/secrets/` mounted as Docker secrets; `AddDockerSecrets()` loads them as config keys and `ReplaceConnectionStringPassword("DistagsDatabase")` injects `Database:DistagsDatabase:Password` into the connection string.

`Bruno/` contains a Bruno collection with requests for every API endpoint — keep it in sync when endpoints change.

## Architecture

### Layering

- **`Distags.Contracts`** – DTOs shared by Core, API and WebApp (`LevelDto`, `LevelIdentifierDto`, `ContributionDto`, …).
- **`Distags.Core`** – a mix of the domain and application layers. Defines an abstract `DistagsDbContext`, entities, and CQRS-style requests:
  - `Commands/<Name>/<Name>Command.cs` + `<Name>CommandHandler.cs` (`ICommand` / `ICommandHandler<T>`, or `ICommand<TResult>` / `ICommandHandler<TCommand,TResult>` for commands that can fail)
  - `Queries/<Name>/<Name>Query.cs` + `<Name>QueryHandler.cs` (`IQuery<TResult>` / `IQueryHandler<TQuery,TResult>`)
  - Handlers are auto-registered via Scrutor in `AddDistagsCore()`; callers use `IRequestDispatcher.DispatchAsync(...)`, which resolves the handler by reflection. Adding a new command/query only requires the two classes.
  - Domain errors: domain logic (e.g. `Logic/LevelTagAdder`, `LevelTagRemover`) returns `DomainResult`/`DomainResult<T>` with a `DomainError` instead of throwing.
  - Application errors are returned, not thrown: commands that can fail return a C# union `<Name>Result` (next to the command) combining `Results/Success` with error records from `Core/Results` (`DistagsError` subclasses such as `UnknownLevelError`, `UserBannedError`, carrying the error details). Handlers translate `DomainError`s into these records. Callers `switch` exhaustively over the result; controllers map errors to problem results (`Distags.Api/DistagsProblemResults.cs`). Queries return `null` for a missing entity instead. `Core/Exceptions` only holds exceptions for programming errors (`IncompleteEntityAggregateException`).
  - Application events: handlers enqueue `IAppEvent`s on the singleton `AppEventQueue`; `AppEventDispatcherService` dispatches them to `IAppEventHandler<T>` implementations (the API's handlers broadcast over SignalR).
  - `Management/` holds shared domain services (`ContributionManager`, `TagChangeManager`, `MaintenanceManager`, `SettingManager<T>` subclasses …); `Filtering/`, `Sorting/`, `Projection/` build EF queryables for level/contribution browsing with cursor pagination.
  - Every tag change is recorded as a `Contribution` (by a user or an AutoTagger) and can be reverted/replayed.
- **`Distags.Persistence`** – PostgreSQL (Npgsql, snake_case naming) implementation of the Core `DistagsDbContext`, registered with `AddDistagsPersistence(connectionString)`. Seeds tags/groups/official levels from `Data/*.csv` via EF `UseSeeding`. `ISequentialLevelActionExecutor` serializes concurrent tag changes per level using a DB lock (see `Database/Triggers`).
- **`Distags.Persistence.Migrations`** – EF migrations only; **`Distags.Persistence.Migrator`** – console app applying them (runs as a one-shot container before the API starts).
- **`Distags.Api`** + **`Distags.Api.Contracts`** – ASP.NET Core controllers mapping request/response contracts to Core queries/commands (mappers in `Mapping/`, Mapperly). Auth: Steam OpenID login → ticket → session token sent as `Authorization` header (custom scheme in `Security/`). SignalR hubs at `/hubs/levels` and `/hubs/contributions`. Levels are addressed via `LevelIdentifierDto` (official by slug, workshop by workshop id) using `LevelIdentifierModelBinder`. Can host the AutoTagger worker in-process when `Distags:Api:ExecuteAutoTaggers` is true.
- **`Distags.WebApp`** – Blazor Server front end. Talks to the API only over HTTP (`DistagsApi/DistagsApiClient.cs`) and SignalR; it does not reference Core/Persistence. Styles are Sass (Bootstrap sources in `Styles/`) compiled by `AspNetCore.SassCompiler` on build.

### Auto-tagging

- `AutoTagging.Abstractions` – `IAutoTagger`, `BaseAutoTagger`, `StrategyAutoTagger`, progress strategies (new/updated levels, cursors) and persisted per-tagger state.
- `AutoTagging.<Name>` projects – one tagger each (Difficulty, Event, GameMode, Length, LevelType, MissingLevel, MaxterCsvImporter). Discovered by Scrutor from any loaded assembly whose name starts with `AutoTagging`, filtered by class name.
- `AutoTagging/AutoTaggerHost` builds an **isolated service provider per tagger** with config section `AutoTagging:<TaggerName>`, Core + Persistence, and the host's shared `AppEventQueue` (so events reach the API's SignalR handlers).
- Runners: `AutoTaggerCli` (one-shot, tagger names as args) and `AutoTaggerWorker` (scheduled background service, used inside the API).

### Other projects

- `SteamDataScraper` – job importing workshop levels/creators from the Steam Web API (`SteamWebApi` client); run periodically via cron as a container.
- `AppHostUtils`, `HttpUtils`, `SerilogUtils` – shared host setup helpers (config/secrets, Serilog sinks).

## Deployment

Docker Compose (`compose.yaml`): Caddy reverse proxy, Postgres 18 (+ backups), migrator, api, webapp, plus jobs under the `jobs` profile. `.env.example` documents required variables (`DISTAGS_VERSION`, hosts, admin Steam IDs, API URLs). Pushing a `vX.Y.Z` tag triggers `.github/workflows/build-transfer-images.yaml`, which builds the images and transfers them to the server over SSH.

## Conventions

- Private fields are `_PascalCase`; library/Core code uses `.ConfigureAwait(false)`.
- Lines are at most 140 characters long. Method headers are wrapped either once before the first parameter, or before every parameter; the closing parenthesis follows the last parameter. For other long lines, choose a sensible wrap or ask the user.
- Files use LF line endings, also in the working tree (`.gitattributes` + `.editorconfig`). Don't write project files with PowerShell `Set-Content`/`Out-File` (they write CRLF), and keep `.gitattributes` free of a BOM (git ignores it only when reading the working-tree copy).
- Commit messages follow Conventional Commits with a scope, e.g. `refactor(level-query): …`, `fix(change-level-tag): …`.
- Create a commit after every logical change.
- If a change or correction to an earlier step is requested or needed, amend the matching commit on the current working branch (or make a `fixup!` commit for it) instead of adding a separate correction commit.
