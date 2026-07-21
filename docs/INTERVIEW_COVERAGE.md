# Interview coverage map

This is the final audit. Concepts are either implemented, demonstrated in scripts, or explicitly explained; explanation-only items are not falsely presented as production features.

| Area | Evidence |
|---|---|
| Runtime and C# foundation | [Milestone 1](MILESTONE_01.md), [Milestone 2](MILESTONE_02.md) |
| OOP, types, delegates, generics, collections, LINQ | [Milestone 2](MILESTONE_02.md) and collection comparison below |
| Async, SOLID, repository, DI, EF Core | [Milestone 3](MILESTONE_03.md) |
| ASP.NET Core, REST, JWT, authorization, validation, upload, CORS, versioning | [Milestone 4](MILESTONE_04.md) |
| Angular architecture, TypeScript/JavaScript | [Milestone 5](MILESTONE_05.md), [Milestone 6](MILESTONE_06.md) |
| HTML, CSS, Bootstrap, responsive layout | [Milestone 6](MILESTONE_06.md) |
| SQL | [SQL interview lab](SQL_INTERVIEW_LAB.md), [`003_interview_lab.sql`](../database/003_interview_lab.sql) |
| HTTP and Azure | [Azure deployment design](AZURE_DEPLOYMENT.md) |
| Git | [Git workflows](GIT_WORKFLOWS.md) and milestone commits |
| Coding and behavioral rounds | [Coding round](CODING_ROUND.md), [Behavioral answers](BEHAVIORAL_PREP.md) |

## Collection selection

| Type | Select it when | Typical cost |
|---|---|---|
| Array | Size is fixed and indexed access dominates | Access O(1) |
| `List<T>` | Ordered, resizable sequence | Access O(1), append amortized O(1) |
| `Dictionary<TKey,TValue>` | Fast lookup by unique key | Average lookup O(1) |
| `HashSet<T>` | Uniqueness or membership matters | Average lookup O(1) |
| `Queue<T>` | FIFO processing | Enqueue/dequeue O(1) |
| `Stack<T>` | LIFO processing | Push/pop O(1) |
| `LinkedList<T>` | A node is already known and local insertion/removal dominates | Node edit O(1), lookup O(n) |
| `SortedDictionary<TKey,TValue>` | Keys must remain sorted during mutation | Lookup/insert O(log n) |
| `ConcurrentDictionary<TKey,TValue>` | Multiple threads need atomic keyed operations | Thread-safe; cost is operation/contention-dependent |

Choose by required semantics, not habit. Concurrent collections do not make a multi-step business workflow atomic.

## Pattern boundary

- Singleton: `ITicketNumberGenerator` and `TimeProvider` are registered once because they hold no request-scoped state. `DbContext` is scoped and must not be singleton.
- Factory: `Ticket.Create` controls valid construction. A separate factory service is justified only when construction needs multiple implementations or external dependencies.
- Repository: focused repository contracts isolate persistence queries without reproducing all of EF Core.
- CQRS: command records such as `CreateTicketCommand` represent writes while ticket queries represent reads. The project uses logical separation, not separate databases.
- MediatR: a mediator dispatches requests to handlers and can add pipeline behaviors. It is explanation-only here because installing it would add indirection without reducing this small application's complexity.

## Web comparison

- REST models resources over HTTP and commonly exchanges JSON. SOAP is a stricter XML envelope protocol often paired with WSDL and enterprise WS-* standards.
- Cookies are client-stored values sent with matching requests. Session is server-side state usually identified by a cookie. JWT is a self-contained signed token; it is not server session storage.
- HTTPS is HTTP protected by TLS. DNS resolves names; TCP provides the reliable transport used by HTTP/1.1 and HTTP/2; IP routes packets. HTTP/3 uses QUIC over UDP.
- CORS is a browser-enforced cross-origin policy, not authentication.
- Cache only with clear ownership, lifetime, invalidation, and user/tenant keying.

## Final rapid questions

1. Trace a ticket creation from Angular form to SQL commit.
2. Why is middleware order security-sensitive?
3. Why is `DbContext` scoped and `AsNoTracking` useful?
4. How does row-version optimistic concurrency prevent lost updates?
5. Why use a focused repository instead of a generic repository?
6. What changes are required to deploy local files and API configuration to Azure?
7. When would a window function be clearer than grouping?
8. When is rebase unsafe?
9. Which collection fits a requirement, and what is its cost?
10. Which project feature would you remove first if it stopped teaching or serving a requirement?
