# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Build solution
dotnet build

# Run API (SQLite in-memory, resets on restart)
dotnet run --project src/MyApp.Api/MyApp.Api.csproj

# Run all tests
dotnet test --logger console;verbosity=detailed

# Run a single test class or method
dotnet test --filter "FullyQualifiedName~CreateProductHandlerTests"
```

## Project Configuration

The project uses **Central Package Management (CPM)**. Package versions are managed in `Directory.Packages.props`. Common build properties (TargetFramework, Nullable, etc.) are defined in `Directory.Build.props`.

API documentation available at `/scalar/v1` when running.

## Architecture

Clean architecture with DDD, CQRS (MediatR), and EF Core targeting .NET 10.

```text
src/
  MyApp.Domain/         # Entities, value objects, domain events, specifications
  MyApp.Application/    # CQRS handlers, validators, behaviors, IAppDbContext
  MyApp.Infrastructure/ # EF Core DbContext, outbox processor, SQLite setup
  MyApp.Api/            # Minimal API endpoints, exception handler, Program.cs
tests/
  MyApp.Tests/          # xUnit v3, NSubstitute, FluentAssertions
```

**Dependency flow:** Domain ← Application ← Infrastructure/API

### Key Patterns

**Specification Pattern** — Query logic lives in `MyApp.Domain/Specifications/`. The abstract `Specification<T>` base holds an expression predicate. `SpecificationEvaluator` in the Application layer applies specs to `IQueryable<T>`. Add new specs in the Domain layer; evaluate them via the evaluator in query handlers.

**CQRS** — Each feature has its own folder under `MyApp.Application/Features/Products/` with a command/query record and an `IRequestHandler`. Register new handlers via MediatR assembly scanning (already configured in `DependencyInjection.cs`).

**Outbox Pattern** — `AppDbContext.SaveChangesAsync` collects domain events from aggregate roots and writes them as `OutboxMessage` rows atomically. `OutboxProcessor` (a hosted service) processes these in the background. This avoids dual-write issues when domain events need external publishing.

**Value Objects** — `Money` and `ProductName` are owned EF Core types configured in `ProductConfiguration.cs`. They validate invariants in their constructors and throw `DomainException` on failure.

**Validation Pipeline** — `ValidationBehavior<TRequest, TResponse>` (MediatR pipeline) runs FluentValidation validators before any handler executes. Validators are auto-registered by assembly scan.

### Testing Approach

- Domain and Application tests use NSubstitute to mock `IAppDbContext` via `DbSetSubstitute` helper.
- Infrastructure tests use `TestDbContextFactory` (real SQLite in-memory connection) to test EF Core behavior.
- Async LINQ is handled by `AsyncQueryableHelper` which wraps in-memory collections as async queryables for mocking.
