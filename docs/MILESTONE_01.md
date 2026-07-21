# Milestone 1 — Solution Foundation and Architecture

## Objective

Choose the smallest useful enterprise domain, establish dependency boundaries, pin the toolchain, initialize Git, and prove that ASP.NET Core starts through one health endpoint. Business features deliberately begin in Milestone 2.

## Interview concepts covered

- Solution versus project, assemblies, namespaces, project references.
- Clean architecture, separation of concerns, dependency inversion, dependency injection.
- `Program.cs`, hosting, middleware order, controllers, Minimal APIs, HTTPS, routing.
- CLR, CTS, CLS, IL, JIT, managed code, garbage collection.
- Git repository initialization and atomic commits.

## Why each project exists

| Project | Responsibility | Interview answer |
|---|---|---|
| `InterviewDesk.Domain` | Enterprise rules and entities | Keeps business rules independent of frameworks. |
| `InterviewDesk.Application` | Use cases and abstractions | Depends on Domain; later enables dependency inversion and testing. |
| `InterviewDesk.Infrastructure` | EF Core, SQL Server, JWT, file storage | Implements Application abstractions without leaking details inward. |
| `InterviewDesk.Api` | HTTP pipeline, DI composition, controllers | Converts HTTP requests into application use cases. |

`Application -> Domain`, `Infrastructure -> Application + Domain`, and `Api -> Application + Infrastructure`. A reference from Domain to Infrastructure would violate the dependency rule.

## Important code

### `global.json`

- `version` pins .NET SDK 10.0.302 for repeatable builds.
- `rollForward: latestPatch` allows only a compatible patch SDK when appropriate; it does not silently jump to another feature band or major version.

### `Program.cs`

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Services.AddControllers();
var app = builder.Build();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapGet("/api/health", () => Results.Ok(new { status = "Healthy" }));
app.MapControllers();
app.Run();
```

- `CreateBuilder` creates the host and loads configuration, logging, and the DI container.
- `ClearProviders` removes host-specific logging providers; `AddConsole` makes the current logging destination explicit and cross-platform. Production can add Azure Application Insights without changing business code.
- `AddControllers` registers services required by attribute-routed API controllers.
- `Build` creates the application; service registration must happen before this call.
- `UseHttpsRedirection` redirects HTTP requests to HTTPS.
- `UseAuthorization` adds authorization middleware. Authentication will be placed before it in Milestone 4 because identity must exist before policies are evaluated.
- `MapGet` is one Minimal API endpoint. It is suitable for a trivial health probe and gives a concrete Minimal API versus controller comparison.
- `Results.Ok` returns HTTP 200 with a JSON body.
- `MapControllers` exposes controller actions through attribute routing.
- `Run` starts the server and blocks until shutdown.

## Runtime explanation

```text
C# source -> compiler -> assembly (.dll containing IL + metadata)
                                |
                                v
                               CLR
                    JIT -> native machine code
```

- CLR executes managed .NET code and provides garbage collection, exception handling, type safety, and runtime services.
- CTS defines how .NET types behave. C# `int` maps to `System.Int32`.
- CLS is the cross-language subset libraries follow for compatibility.
- The compiler emits Intermediate Language and metadata into an assembly.
- JIT compiles methods to native code when required.
- Managed code runs under CLR services. Unmanaged code runs outside them and needs explicit interop/resource handling.
- Garbage collection reclaims unreachable managed objects. It does not guarantee timely release of unmanaged resources; `IDisposable` handles deterministic cleanup.
- A namespace organizes type names. An assembly is the compiled deployment/versioning unit. They are not equivalent.

## Likely interview questions

1. Why separate Domain and Infrastructure?
   - Domain rules should not depend on EF Core or SQL Server. Infrastructure depends inward and can be replaced.
2. Is this full Clean Architecture?
   - It uses its essential dependency rule with four pragmatic projects; it avoids extra layers that add no interview value.
3. Minimal API versus controller?
   - Minimal APIs reduce ceremony for small endpoints. Controllers better organize larger APIs and support controller conventions and filters.
4. What happens after `dotnet build`?
   - C# compiles to IL and metadata in assemblies; CLR loads them and JIT compiles executed methods.
5. Why is middleware order important?
   - Each middleware wraps the next. Authentication must precede authorization, and exception handling should be early enough to catch downstream failures.
6. How does built-in DI support SOLID?
   - Consumers depend on abstractions, and the composition root chooses implementations, supporting dependency inversion and single responsibility.

## Follow-up questions

- JIT versus ahead-of-time compilation?
- What is an assembly manifest?
- Why can GC not replace `Dispose`?
- Transient versus scoped versus singleton lifetime?
- Why should Infrastructure not be referenced by Domain?
- When would you choose a modular monolith or microservices instead?

## Common mistakes

- Putting EF Core attributes, HTTP DTOs, or controller logic in Domain.
- Treating folder separation as architecture while references still point outward.
- Calling `Build` before all services are registered.
- Placing authorization before authentication.
- Claiming GC immediately frees objects or unmanaged resources.
- Using a repository per table without a use-case need.
- Starting with microservices for a three-day preparation project.

## Coding round

1. Easy: Return whether an input string is a palindrome while ignoring case.
2. Easy: Find the second-largest distinct value in an integer array.
3. Easy–medium: Count word frequencies with `Dictionary<string, int>`.
4. Medium: Remove duplicate ticket tags while preserving first-seen order using a `HashSet<string>`.
5. Medium: Validate balanced `()`, `[]`, and `{}` using `Stack<char>`.

For each, state time and space complexity before coding. Implementations are deferred so this milestone stays focused and no unrequested test files are created.

## Git checkpoint

Repository initialization is complete. Review before creating the milestone commit:

```powershell
git status
git add .
git commit -m "chore: establish InterviewDesk solution foundation"
```

`push` requires a configured remote and is not performed here.

## What to Remember for the Interview

- Clean architecture is primarily a dependency rule: dependencies point toward business rules.
- Assembly = compiled IL and metadata; namespace = logical type-name organization.
- CLR provides managed execution; JIT converts IL to native code; GC reclaims unreachable managed memory.
- Register services before `Build`; order authentication before authorization.
- Controllers suit structured APIs; Minimal APIs suit small endpoints.
- DI is the mechanism; dependency inversion is the design principle.
