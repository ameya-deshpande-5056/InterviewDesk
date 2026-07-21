# Milestone 3 - EF Core, SQL Server, Repository, Service, and CRUD

## Objective

Persist the domain model in SQL Server and expose ticket CRUD without leaking EF Core entities into HTTP. This milestone adds EF Core 10, a migration, repository and service boundaries, DI registration, pagination, validation, async queries, indexes, relationships, transactions, and optimistic concurrency.

## Interview answer first

"The controller handles HTTP, the service coordinates the use case, the repository owns EF queries, and the domain owns business rules. Read queries use projections and `AsNoTracking`; write queries use tracking. SQL Server `rowversion` prevents lost updates. `SaveChangesAsync` is the unit-of-work boundary and wraps its changes in a transaction."

## Request flow

```text
HTTP request
    |
TicketsController       model binding, status codes
    |
ITicketService          use-case orchestration
    |
ITicketRepository       persistence abstraction
    |
InterviewDeskDbContext  change tracking + unit of work
    |
SQL Server
```

Dependencies point inward:

```text
Api -> Application abstractions <- Infrastructure implementations
                  |
                  v
                Domain
```

## Endpoints

| Verb | Route | Result |
|---|---|---|
| GET | `/api/tickets?pageNumber=1&pageSize=20&status=New` | Paginated projection |
| GET | `/api/tickets/{id}` | Ticket details or 404 |
| POST | `/api/tickets` | Creates ticket, returns 201 and `Location` |
| PUT | `/api/tickets/{id}` | Updates details using row version |
| PATCH | `/api/tickets/{id}/status` | Applies a valid workflow transition |
| DELETE | `/api/tickets/{id}?rowVersion=...` | Deletes or returns 404/409 |

HTTP meaning:

- GET is safe and idempotent.
- POST creates a server-identified resource and is not inherently idempotent.
- PUT replaces the editable representation and should be idempotent for the same version.
- PATCH changes one part of the resource.
- DELETE removes the resource and returns 204 without a response body.
- 400 means invalid input, 404 missing resource, and 409 concurrent modification.

## Why each feature exists

| Feature | Reason | Interview topics |
|---|---|---|
| `DbContext` | EF session and unit of work | tracking, identity map, SaveChanges, DI lifetime |
| `DbSet<T>` | Query and persist entity sets | LINQ, deferred execution, CRUD |
| Fluent configurations | Keep persistence details out of Domain | separation of concerns, keys, constraints, relationships |
| Ticket-specific repository | Centralize meaningful queries | Repository, dependency inversion, testing boundary |
| Service layer | Coordinate validation, clock, repository, commit | SRP, DI, async, transactions |
| DTO projections | Return only required columns | performance, API contracts, security |
| `AsNoTracking` | Avoid tracking read-only results | EF performance, change tracker |
| Pagination | Bound memory, payload, and query work | `Skip`, `Take`, indexes, deterministic ordering |
| SQL `rowversion` | Detect stale updates/deletes | optimistic concurrency, 409 Conflict |
| Migration | Version schema with code | Code First, deployment, rollback |
| Exception middleware | One error mapping path | middleware, order, logging, Problem Details |

## Important code explained

### `InterviewDeskDbContext`

```csharp
public sealed class InterviewDeskDbContext : DbContext, IUnitOfWork
```

- `DbContext` tracks entity state and translates LINQ expression trees to SQL.
- `IUnitOfWork` keeps Application independent of EF while reusing the existing context; no wrapper duplicates `SaveChanges`.
- The context is scoped: one instance per HTTP request.

```csharp
public DbSet<Ticket> Tickets => Set<Ticket>();
```

- `DbSet<T>` represents an entity set and implements `IQueryable<T>`.
- Building an `IQueryable` is deferred; SQL runs at terminal operations such as `ToListAsync`, `SingleOrDefaultAsync`, or `CountAsync`.

```csharp
modelBuilder.ApplyConfigurationsFromAssembly(...)
```

- EF discovers every `IEntityTypeConfiguration<T>` in Infrastructure.
- Domain remains free from EF attributes.

`SaveChangesAsync` catches `DbUpdateConcurrencyException` and translates it into an Application exception. The custom middleware maps that exception to HTTP 409.

### Keys, relationships, constraints, and indexes

- `Id` is the primary key for every entity.
- `Ticket.CategoryId`, `CreatedByUserId`, and `AssignedToUserId` are foreign keys.
- `TicketComment.TicketId` and `AuthorId` are foreign keys.
- Category deletion, user deletion, and ticket references use `Restrict` to protect history.
- Ticket deletion cascades to its owned comments.
- Unique indexes enforce ticket number, normalized email, and category name uniqueness.
- `(Status, CreatedAtUtc)` supports the filtered, ordered ticket-list query.
- Maximum lengths become SQL column constraints and prevent unbounded `nvarchar(max)` columns.

```csharp
builder.Property<byte[]>("RowVersion").IsRowVersion().IsRequired();
```

- This is a shadow property: concurrency storage stays out of the domain model.
- SQL Server changes the eight-byte value on every update.
- EF includes the original token in the update/delete `WHERE` clause. Zero affected rows means another writer changed or removed the record.

### Repository

```csharp
var query = _dbContext.Tickets.AsNoTracking();
```

- Read-only queries avoid change-tracker snapshots and identity-resolution overhead.
- Update queries intentionally omit `AsNoTracking`, so domain changes are detected by `SaveChangesAsync`.

```csharp
query.Where(...).OrderByDescending(...).Skip(...).Take(...).Select(...)
```

- `Where`, `OrderBy`, `Skip`, `Take`, and `Select` build one expression tree.
- `ToListAsync` executes it as parameterized SQL.
- Ordering is deterministic before pagination; pagination without ordering is unstable.
- Projection prevents loading full entities for list responses.

`CountAsync` executes immediately for metadata. `ToListAsync` is a second immediate execution for the current page. Calling only `Where` or `Select` does not execute SQL.

The repository is ticket-specific. A generic `Add/Get/Delete<T>` repository would copy `DbSet<T>` without expressing application queries, so it is deliberately absent.

### Service layer

Constructor injection supplies repository interfaces, unit of work, ticket-number generator, and `TimeProvider`. This supports dependency inversion: Application owns contracts; Infrastructure implements them.

`TimeProvider` avoids hardcoding `DateTimeOffset.UtcNow`, making clock behavior replaceable without changing the domain.

Create flow:

```text
validate category/user -> create domain object -> AddAsync -> SaveChangesAsync -> project details
```

Update flow:

```text
load tracked ticket -> set client's original rowversion
-> call domain behavior -> SaveChangesAsync -> return fresh projection
```

One `SaveChangesAsync` call is transactional by default for relational providers: either all generated statements succeed or they roll back. Use an explicit transaction when a use case requires multiple `SaveChanges` calls or coordinated database operations. Do not add one around a single save without a reason.

### Controller and model binding

API request records use `Required`, `StringLength`, `Range`, and `EnumDataType`. `[ApiController]` automatically returns validation errors before the action executes.

Controllers map HTTP contracts to Application commands. They never bind `Ticket` directly, preventing over-posting and persistence coupling.

`CreatedAtAction` returns 201 and a `Location` header pointing to the new ticket. `ActionResult<T>` allows either a typed success body or another HTTP result such as 404.

### Exception middleware and order

The custom middleware is first, so it can catch failures from HTTPS redirection, future authentication/authorization, routing, and controllers.

```text
Exception handler -> HTTPS -> Authorization -> Endpoints
```

- Expected input failures become 400.
- concurrency becomes 409.
- unexpected exceptions are logged and return a generic 500 without leaking internals.
- client cancellation is not reported as a server fault.

## EF Core interview concepts

### Code First versus Database First

- Code First: define C# model/configuration, create migrations, apply them. This project uses it.
- Database First: begin with an existing database and reverse-engineer entity/context code.
- Scaffold example: `dotnet ef dbcontext scaffold "connection" Microsoft.EntityFrameworkCore.SqlServer`.
- Scaffolding is generation, not ongoing synchronization. Re-scaffolding can overwrite custom generated code; separate custom logic carefully.

### Migrations

`InitialCreate` contains reversible `Up` and `Down` operations. The model snapshot records EF's last known schema model for future diffs.

Commands:

```powershell
dotnet tool restore
dotnet ef migrations add Name --project src/InterviewDesk.Infrastructure --startup-project src/InterviewDesk.Api
dotnet ef database update --project src/InterviewDesk.Infrastructure --startup-project src/InterviewDesk.Api
dotnet ef migrations script --idempotent --project src/InterviewDesk.Infrastructure --startup-project src/InterviewDesk.Api
```

Production deployments should review and run generated SQL through CI/CD rather than letting every application instance migrate on startup.

### Change tracking

EF states are `Detached`, `Unchanged`, `Added`, `Modified`, and `Deleted`. Tracked writes use original/current values to generate SQL. `AsNoTracking` is preferable for read-only queries.

### Loading strategies

- Eager loading: `Include` and `ThenInclude` load related data in the initial query.
- Explicit loading: call `Entry(entity).Collection(...).LoadAsync()` when a tracked entity later needs a relation.
- Lazy loading: navigation access triggers a query, usually through proxies. It is not enabled here because hidden queries create N+1 problems and serialization surprises.
- Projection is used here instead of `Include` because the API needs DTO columns, not complete entity graphs.

Actual eager-loading shape for the current model:

```csharp
context.Tickets
    .Include(ticket => ticket.Comments);
```

`ThenInclude` continues from an included navigation to another navigation. This model stores only `TicketComment.AuthorId`, so no `Author` navigation exists and no fake `ThenInclude` is added merely for demonstration.

## Async interview concepts

- `Task` represents an asynchronous operation without a result; `Task<T>` produces `T`.
- `await` asynchronously waits without blocking the request thread.
- EF async methods free the thread while SQL Server performs I/O.
- `Task.Run` is for CPU-bound work moved to the thread pool; wrapping EF calls in it wastes threads.
- `.Result` and `.Wait()` block. In environments with a synchronization context they can deadlock when the continuation needs the blocked context.
- ASP.NET Core normally has no request synchronization context, but blocking still harms throughput.
- Library code may use `ConfigureAwait(false)` when context capture matters. It is usually unnecessary in ASP.NET Core application code.
- `CancellationToken` flows from the disconnected HTTP request into service and EF calls.

## SOLID in this milestone

- Single Responsibility: controller, service, repository, context, and entity have distinct reasons to change.
- Open/Closed: repository implementations can change behind Application interfaces.
- Liskov Substitution: any correct implementation must honor interface behavior.
- Interface Segregation: focused ticket/reference/unit-of-work interfaces avoid a large data-service interface.
- Dependency Inversion: Application depends on its abstractions; Infrastructure depends on and implements them.

## Likely interview questions

1. Why Repository if EF already has `DbSet`?
   - Use it for application-specific query boundaries and dependency inversion, not to duplicate every `DbSet` method.
2. Why service layer?
   - It coordinates a complete use case across validation, clock, repositories, domain behavior, and commit.
3. Tracking versus `AsNoTracking`?
   - Tracking enables updates and identity management; no-tracking reduces overhead for reads.
4. What does `SaveChanges` do?
   - Detects changes, creates commands, executes them transactionally, and updates tracked state.
5. How does optimistic concurrency work?
   - The client returns the original rowversion; EF adds it to the write predicate; no matching row becomes a concurrency exception and HTTP 409.
6. Why projection instead of `Include`?
   - Projection selects only response fields and avoids materializing a full entity graph.
7. Deferred versus immediate LINQ execution?
   - Query operators build an expression; terminal methods execute and materialize results.
8. Why indexes?
   - They accelerate filters/order/uniqueness at the cost of storage and slower writes.
9. Why not call `Task.Run` for EF queries?
   - Database work is already asynchronous I/O; `Task.Run` only consumes another thread.
10. Does `SaveChanges` always need an explicit transaction?
    - No. A relational `SaveChanges` is transactional when multiple statements are required.

## Follow-up questions

- `IQueryable<T>` versus `IEnumerable<T>`?
- Split query versus single query for multiple collections?
- What causes the N+1 query problem?
- How do migration snapshots work?
- Can indexes make performance worse?
- Optimistic versus pessimistic locking?
- What happens if the row was deleted instead of updated?
- How would keyset pagination replace `Skip/Take`?
- How would you test repository SQL translation?
- Why should connection strings use environment variables in Azure?

## Common mistakes

- Returning EF entities directly from controllers.
- Tracking every read query.
- Calling `ToList` before `Where`, causing in-memory filtering.
- Paginating without deterministic ordering.
- Using a repository that only mirrors `DbSet<T>`.
- Trusting a client update without a concurrency token.
- Catching `DbUpdateConcurrencyException` and silently overwriting data.
- Enabling lazy loading without understanding N+1 queries.
- Applying migrations automatically from every production instance.
- Committing production credentials in `appsettings.json`.
- Blocking async calls with `.Result` or `.Wait()`.

## Coding round

1. Easy: Paginate an array using page number and page size with input validation.
2. Easy-medium: Group tickets by status and count each group using LINQ.
3. Medium: Return the newest ticket per category.
4. Medium: Find duplicate normalized emails using `GroupBy` and `Having`-equivalent LINQ.
5. Medium: Implement an LRU cache using `Dictionary<TKey, LinkedListNode<T>>` and `LinkedList<T>`.
6. Medium: Process concurrent ticket counters safely with `ConcurrentDictionary<TKey, TValue>`.
7. Infosys level: Given ticket intervals, merge overlapping SLA windows.
8. SQL: Return categories having more than five open tickets using `GROUP BY` and `HAVING`.

## Files produced

- EF migration and model snapshot under `Persistence/Migrations`.
- Reviewed idempotent SQL script: `database/001_initial_schema.sql`.
- Local EF tool manifest pins `dotnet-ef` 10.0.10.

## Git checkpoint

```powershell
git status
git add .
git commit -m "feat: add EF Core ticket CRUD"
```

## What to Remember for the Interview

- `DbContext` is both change tracker and unit of work; `DbSet` is the query/entity-set surface.
- Use tracking for writes and `AsNoTracking` plus projections for reads.
- LINQ queries are deferred until a terminal operation.
- One `SaveChanges` is transactionally atomic for relational providers.
- SQL Server `rowversion` implements optimistic concurrency; stale writes return 409.
- Repositories should express application queries, not duplicate all EF methods.
- Validate and paginate at both HTTP and Application boundaries.
- Avoid lazy-loading N+1 queries, unnecessary `Task.Run`, `.Result`, and `.Wait()`.
- Code First uses migrations; Database First uses scaffolding.
