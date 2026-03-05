# Coding Reference

## Project Overview

- **Type:** ASP.NET Core Web API (.NET 10, C#)
- **Architecture:** Minimal API style (no controllers) using WolverineFx for HTTP routing, messaging, and middleware
- **Database:** PostgreSQL via Marten (document/event store), accessed through WolverineFx.Marten
- **Solution file:** `wolvefx.slnx` (new `.slnx` format)
- **Projects:**
  - `WebApp/` — the main API application
  - `WebApp.IntegrationTests/` — xUnit integration test project (all tests are integration tests)

## Environment Setup

Docker must be running for integration tests (Testcontainers spins up `postgres:18-alpine`).

## Build & Run Commands

```sh
nix develop --command dotnet restore                              # restore NuGet packages
nix develop --command dotnet build                                # build entire solution
nix develop --command dotnet build WebApp/WebApp.csproj           # build main app only
nix develop --command dotnet run --project WebApp/WebApp.csproj   # run the API locally
```

## Test Commands

All tests require Docker running (Testcontainers starts a real PostgreSQL instance).

```sh
# Run all tests
nix develop --command dotnet test

# Run all tests in a specific project
nix develop --command dotnet test WebApp.IntegrationTests/WebApp.IntegrationTests.csproj

# Run a single test by fully qualified name
nix develop --command dotnet test WebApp.IntegrationTests/WebApp.IntegrationTests.csproj \
  --filter "FullyQualifiedName=WebApp.IntegrationTests.Products.CreateProductTests.Create_ValidProduct_ReturnsCreatedWithLocationHeader"

# Run all tests in a class
nix develop --command dotnet test WebApp.IntegrationTests/WebApp.IntegrationTests.csproj \
  --filter "ClassName=WebApp.IntegrationTests.Products.CreateProductTests"

# Run tests matching a keyword in the display name
nix develop --command dotnet test WebApp.IntegrationTests/WebApp.IntegrationTests.csproj \
  --filter "Create_ValidProduct"
```

The `--filter` flag uses VSTest filter expression syntax. The test adapter is `xunit.runner.visualstudio`.

## Code Style

### Formatting

- **Indentation:** 4 spaces (no tabs)
- **Braces:** Allman style — opening brace on its own line for types and methods; inline for lambdas and one-liners
- **No trailing whitespace** on any line
- **Files must end with a newline**
- No `.editorconfig` is present; follow these conventions manually

### Namespaces

- Use **file-scoped namespaces** throughout:

  ```csharp
  namespace WebApp.Products.Models;
  ```

### `using` Directives

- `ImplicitUsings` is enabled — do **not** add explicit usings for `System`, `System.Collections.Generic`, `System.Linq`, `System.Threading.Tasks`, etc.
- Order: NuGet / third-party namespaces first, then project namespaces. No strict alphabetical sort required within groups.

  ```csharp
  using Marten;
  using Wolverine;
  using Wolverine.Http;
  using WebApp.Products.Models;
  ```

### Types

- `Nullable` is **enabled** — use `T?` for nullable references and `null!` for properties initialized outside the constructor (e.g., via test lifecycle methods).
- Use **`record`** for DTOs, commands, and domain events (immutable data carriers).
- Use **`class`** for domain entities with behavior and factory methods.
- Use **`public static class`** for WolverineFx HTTP endpoint handlers.
- Use **`abstract class`** for shared test base classes.

### Naming Conventions

| Element | Convention | Example |
|---|---|---|
| Types, methods, properties | `PascalCase` | `ProductDto`, `Handle`, `CreatedAt` |
| Private fields | `_camelCase` | `_container`, `_host` |
| Local variables & parameters | `camelCase` | `product`, `sessionId` |
| Unused parameters | discard `_` | `void Handle(string _, ...)` |
| Test methods | `Method_Scenario_ExpectedResult` | `Create_ValidProduct_ReturnsCreatedWithLocationHeader` |
