# Milestone 7 — SQL, Azure, Git, coding, and interview closeout

## Objective

Finish the interview-preparation application with database exercises, a deployable CI artifact path, Git workflows, coding practice, behavioral answers, and a complete concept audit.

## Why these artifacts exist

| Artifact | Interview purpose |
|---|---|
| `database/003_interview_lab.sql` | Explain SQL using the real ticket schema, not isolated trivia |
| `azure-pipelines.yml` | Trace repeatable CI from source to deployable artifacts |
| `staticwebapp.config.json` | Preserve Angular client routing after static deployment |
| Deployment design | Discuss App Service, Azure SQL, Blob Storage, configuration, CI/CD, TLS, and caching |
| Git workflow | Explain safe collaboration and history choices |
| Coding/behavioral packs | Practice implementation reasoning and truthful project narratives |
| Coverage map | Prove every mandatory topic has a specific home |

## Important SQL lines

- The audit table uses primary, foreign, check, and default constraints to protect data at the database boundary.
- `ROW_NUMBER`, `RANK`, and `DENSE_RANK` demonstrate different tie behavior.
- `usp_AssignTicket` uses `XACT_ABORT`, an explicit transaction, row-version validation, and `TRY/CATCH` with `THROW`.
- The trigger reads the full `inserted` and `deleted` sets; assuming one affected row is a common production bug.
- Queue indexes match useful filter and sort paths. Extra indexes are not free because every write must maintain them.

## Likely questions

1. Why use a stored procedure when EF Core can issue SQL?
2. What are the ACID properties and how do isolation levels trade consistency for concurrency?
3. How do `ROW_NUMBER`, `RANK`, and `DENSE_RANK` differ on ties?
4. Why deploy the API and SPA as separate artifacts?
5. How should secrets and environment-specific configuration be supplied?
6. Merge or rebase: which is appropriate for shared history?
7. What would you monitor immediately after deployment?

## Follow-ups

- Explain deadlocks and why consistent lock order and short transactions help.
- Compare Azure deployment slots with rebuilding the same environment in place.
- Replace `LocalFileStorage` with Blob Storage without changing application use cases.
- Explain why database rollback is not always symmetric with application rollback.

## Common mistakes

- Applying an index without checking the query shape or execution plan.
- Writing a single-row trigger.
- Committing credentials or an environment URL.
- Running destructive schema changes automatically during application startup.
- Rebasing shared commits or resolving conflicts without building.
- Claiming invented behavioral metrics or responsibilities.

## Coding round

Complete the progressive [coding set](CODING_ROUND.md) and the schema exercises in the [SQL lab](SQL_INTERVIEW_LAB.md). State assumptions and complexity before coding.

## What to Remember for the Interview

- Constraints preserve validity; transactions preserve a unit of work; isolation controls concurrent visibility.
- Window functions retain rows while calculating across a partition; grouping collapses rows.
- CI builds one traceable artifact. CD promotes that artifact with configuration supplied by the environment.
- App Service hosts the API, Static Web Apps hosts Angular, Azure SQL stores relational data, and Blob Storage stores attachments.
- Merge preserves topology. Rebase rewrites commits. Use the choice deliberately.
- Never claim a pattern, optimization, incident, or result that cannot be explained with evidence.
