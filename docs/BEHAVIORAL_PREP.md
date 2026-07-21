# Behavioral interview answers

Replace bracketed facts with truthful personal details. Keep each answer near 60–90 seconds and expect follow-up questions.

## Tell me about yourself

I am a .NET and Angular developer with about 1.5 years of experience building and supporting business applications. My work has included C#, ASP.NET Core APIs, SQL, Angular, debugging, and collaborating through Git. I focus on understanding the requirement, delivering a small reliable change, and validating the complete request path. I built InterviewDesk to deepen the same skills: layered API design, EF Core, JWT authorization, reactive Angular forms, SQL, and deployment planning. I am now looking for a role where I can contribute to enterprise delivery while growing in system design and cloud engineering.

## Explain your project

InterviewDesk is a helpdesk ticket system. Angular provides login, protected routes, ticket filtering, pagination, creation, editing, status changes, and attachments. ASP.NET Core exposes versioned REST endpoints with JWT authentication and role/policy authorization. The application layer owns use cases, the domain owns business rules, and EF Core with SQL Server handles persistence and optimistic concurrency. I can trace one ticket from its reactive form through the API, validation, service, repository, generated SQL, and response.

## Explain your architecture

The dependency direction is API to Application, Infrastructure to Application, and Application to Domain. Domain contains rules without HTTP or database dependencies. Application coordinates use cases through interfaces. Infrastructure implements persistence and technical services. API owns transport, security, middleware, and composition. This separation keeps business rules testable and prevents controllers from becoming transaction scripts.

## Why Repository Pattern?

Repositories give application services task-focused persistence operations and keep EF queries out of controllers. They centralize query details such as `AsNoTracking`, includes, paging, and concurrency. EF Core already implements repository and unit-of-work ideas, so I would not add a generic repository that only repeats every `DbSet` method.

## Why Dependency Injection?

DI makes dependencies explicit through constructors and lets the composition root select implementations and lifetimes. In this project, application code depends on interfaces while `Program.cs` and Infrastructure register repositories, token generation, file storage, and time. The important lifetime rule is that a scoped EF `DbContext` must not be captured by a singleton.

## Explain SOLID with your code

Single responsibility separates controllers, services, repositories, and storage. Open/closed and dependency inversion let a Blob implementation replace `LocalFileStorage` through `IFileStorage`. Interface segregation keeps contracts focused. Liskov substitution means any implementation must preserve its interface's behavior, not merely compile. I avoid claiming SOLID from folder count; the evidence is replaceable dependencies and rules owned by the right layer.

## Explain JWT implementation

Login verifies the stored password representation and issues a signed token containing identity, role, and claims. The authentication middleware validates signature, issuer, audience, and expiry. Authorization then evaluates roles or policies before controller execution. JWT is signed, not encrypted by default, so I never place secrets in its payload and still require HTTPS.

## Explain Entity Framework Core

`InterviewDeskDbContext` maps entities and relationships to SQL Server. Migrations version the schema. Read queries use `AsNoTracking` where updates are unnecessary; writes are tracked and persisted by `SaveChangesAsync`. A row-version token detects conflicting updates. Repositories shape LINQ queries, paging, and eager loading, while the application service controls the use case.

## Explain Angular architecture

The Angular application uses standalone components, lazy feature routes, services for HTTP and authentication, a guard for protected navigation, and an interceptor for the bearer token. Reactive forms own validation, RxJS models asynchronous data, and a `BehaviorSubject` exposes authentication state. OnPush components, stable tracking, and route-level lazy loading limit unnecessary work.

## Explain the APIs you built

The API includes login, reference-data lookup, paginated ticket listing, ticket detail, create, update, status change, delete, and attachment upload. Routes are versioned. Responses use appropriate status codes, validation failures are centralized, authorization is policy-based, and concurrency conflicts return a conflict response rather than silently overwriting data.

## What did you personally do?

I designed the feature slices, implemented the API and Angular flows, modeled the database, added authentication and authorization, handled validation and concurrency, and verified the full workflow. For a team project, I would replace this answer with my exact owned modules, decisions, and measurable results; I would not claim other people's work.

## Hardest bug

Use a real incident: "A request failed only under [condition]. I reproduced it with [minimal case], traced [logs/network/database], and found [root cause]. I fixed [specific layer], added [permitted regression check], and verified [result]. The lesson was [one concrete prevention]." Do not invent metrics or a production outage.

## One optimization

In InterviewDesk, list queries project only the required fields, use `AsNoTracking`, paginate on the server, and have indexes aligned to filtering and ordering. Angular lazy-loads feature routes and uses OnPush plus stable row tracking. I would show the before/after query plan or measurement in a real project; I would not invent a performance percentage.

## One difficult design decision

I chose focused repositories instead of a generic repository. The generic version looked reusable but mostly duplicated EF Core and hid useful query operations. Focused interfaces made application needs explicit while keeping LINQ and persistence details in Infrastructure. The trade-off is more named methods, which I accept because their intent is clearer.

## Why are you changing jobs?

I have built a useful foundation in my current role and now want broader ownership of full-stack features and more exposure to cloud-based enterprise delivery. I am looking for stronger technical challenges and structured growth, while carrying forward what I learned from my current team. Keep the answer positive and replace this with the exact truthful motivation.

## Conflict with a teammate

On [real disagreement], I first restated the shared goal and asked each person to show the technical risk behind their preference. We compared the options against requirement, delivery time, maintainability, and evidence from a small test. We recorded the decision and split ownership clearly. The outcome was [truthful result]. The key was challenging the approach without making the discussion personal.

## Missed deadline

On [real task], I underestimated [specific uncertainty]. As soon as the risk became clear, I told the lead what was complete, what remained, and the impact. We reduced or resequenced scope and agreed on a revised checkpoint. I then delivered [truthful result]. Since then I break uncertain work into earlier checkpoints and raise risk before the deadline, not at it.

## Production issue

For [real issue], I first limited impact using the team's approved rollback or feature-control process. I gathered timestamps, correlation IDs, logs, recent changes, and database evidence before changing code. After identifying [cause], I applied the smallest reviewed fix, monitored recovery, and documented prevention. If you have not owned a production incident, say so and explain how you assisted one; do not fabricate ownership.

## Why Infosys?

I want broader exposure to enterprise client problems and a delivery environment where engineering discipline matters. Infosys specifically appeals to me because its careers material emphasizes structured learning, reskilling, and opportunities across technical paths. That fits my goal of contributing with .NET and Angular now while developing deeper cloud and architecture skills. Source: [Infosys learning and development](https://www.infosys.com/careers/graduates/learning-development.html).

## Why should we hire you?

I can contribute at the level expected from 1.5 years of experience without overstating what I know. I can implement and debug a feature across Angular, an ASP.NET Core API, and SQL; explain my design choices; use Git safely; and ask focused questions when requirements are unclear. InterviewDesk demonstrates that range. I also take feedback directly and turn it into a verified change.

## Strengths

My strength is structured debugging across layers. I reproduce the problem, inspect the browser request, API logs, application flow, and SQL evidence, then change the smallest responsible layer. My second strength is communicating status and risk early. Support both claims with one real example each.

## Weakness

Earlier I sometimes spent too long solving uncertainty alone before asking for context. I now time-box investigation, write down what I tested, and ask a precise question with evidence. This preserves ownership while reducing wasted time. Use this only if it is true; otherwise choose a real, non-fatal weakness and show a current control.

## Five-year plan

In five years I want to be a dependable senior full-stack engineer who can own a service from requirement through production, mentor newer developers, and make sound cloud and data decisions. My near-term focus is strong .NET, Angular, SQL, testing, and Azure delivery fundamentals. I care more about growing responsibility and demonstrated skill than a title on a fixed date.
