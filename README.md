# InterviewDesk

InterviewDesk is a compact enterprise helpdesk ticketing system built specifically for .NET and Angular interview preparation.

## Why helpdesk

A ticket naturally connects users, roles, comments, attachments, status workflows, audit history, pagination, concurrency, reporting, and notifications. This covers more interview topics with fewer artificial features than employee CRUD.

## Architecture

```text
Angular 22 SPA
      |
      | HTTPS / JSON / JWT
      v
ASP.NET Core API
      |
      v
Application services
      |
      v
Domain model
      ^
      |
Infrastructure (EF Core, SQL Server, files, JWT)
```

Dependency direction:

```text
Api -> Application <- Infrastructure
          |
          v
        Domain
```

The Domain project knows nothing about databases or HTTP. Application coordinates use cases. Infrastructure implements persistence and external concerns. API owns HTTP configuration and endpoints.

## Milestones

1. Solution foundation and architecture — complete.
2. Domain model and C# fundamentals — complete.
3. EF Core, SQL Server, repository, service layer, CRUD, pagination, and concurrency — complete.
4. JWT, authorization, middleware, validation, Swagger, versioning, upload, and CORS — complete.
5. Angular shell, routing, authentication, guards, interceptor, and RxJS state — complete.
6. Ticket UI, reactive forms, performance, HTML/CSS, and error handling — complete.
7. SQL interview lab, Azure deployment design, Git workflows, coding round, and behavioral answers — complete.

Detailed work stops after each milestone as requested. Review [Milestone 1](docs/MILESTONE_01.md), [Milestone 2](docs/MILESTONE_02.md), [Milestone 3](docs/MILESTONE_03.md), [Milestone 4](docs/MILESTONE_04.md), [Milestone 5](docs/MILESTONE_05.md), [Milestone 6](docs/MILESTONE_06.md), and [Milestone 7](docs/MILESTONE_07.md).

Final preparation: [coverage map](docs/INTERVIEW_COVERAGE.md), [SQL lab](docs/SQL_INTERVIEW_LAB.md), [Azure deployment](docs/AZURE_DEPLOYMENT.md), [Git workflows](docs/GIT_WORKFLOWS.md), [coding round](docs/CODING_ROUND.md), and [behavioral answers](docs/BEHAVIORAL_PREP.md).

## Run the backend

Prerequisite: .NET SDK 9.0.304 or a compatible .NET 9 patch.

```powershell
dotnet restore
dotnet tool restore
dotnet ef database update --project src/InterviewDesk.Infrastructure --startup-project src/InterviewDesk.Api
$env:Jwt__SigningKey = "replace-with-at-least-32-random-characters"
dotnet run --project src/InterviewDesk.Api
```

Run `database/002_demo_seed.sql` only for local practice. Open `/swagger`; log in with `admin@interviewdesk.local` / `Demo@12345`.

## Run the frontend

Prerequisite: Node 24.15 or newer within Angular 22's supported range.

```powershell
cd frontend
npm install
npm start
```

Open `http://localhost:4200` while the API is running at `http://localhost:5135`.
