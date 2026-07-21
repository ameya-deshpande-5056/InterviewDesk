# SQL Interview Lab

Run `database/003_interview_lab.sql` only against the local `InterviewDesk` training database. The script was executed successfully on SQL Server LocalDB.

## Schema relationships

```text
Users 1 ------ * Tickets * ------ 1 TicketCategories
  |                 |
  |                 1
  |                 |
  +------ * TicketComments

Tickets 1 ------ * TicketAudit (logical history; no FK so deletes retain audit)
```

## Keys and constraints

- Primary key: uniquely identifies a row; every table uses `Id`.
- Foreign key: enforces references such as `Tickets.CategoryId` to `TicketCategories.Id`.
- Unique index: enforces business uniqueness for ticket number, email, and category name.
- `NOT NULL`: makes required columns mandatory.
- `CHECK`: `TicketAudit.Action` permits only INSERT, UPDATE, or DELETE.
- `DEFAULT`: supplies audit timestamp and database principal.
- `rowversion`: database-generated concurrency token; it is not a date/time.

Candidate key means any minimal unique key. The chosen candidate becomes the primary key; alternatives remain alternate keys. A composite key uses multiple columns. This schema uses surrogate GUID primary keys and separate unique business indexes.

## Normalization

- First normal form: each column holds one atomic value; comments are rows, not comma-separated text inside a ticket.
- Second normal form: every non-key attribute depends on the whole key. Single-column primary keys make partial-key dependency irrelevant here.
- Third normal form: category name lives in `TicketCategories`, and user name/email live in `Users`; tickets store foreign keys instead of duplicated descriptive values.

Normalization reduces update anomalies. Reporting sometimes uses views or a warehouse rather than denormalizing the transactional schema prematurely.

## Joins

- `INNER JOIN` returns only matching rows. Ticket-to-category and ticket-to-creator are required relations.
- `LEFT JOIN` preserves every left row. Ticket-to-assignee is optional, so it includes unassigned tickets.
- `RIGHT JOIN` is the reversed form of left join and is usually rewritten for readability.
- `FULL OUTER JOIN` returns matches plus unmatched rows from both sides. The audit trigger uses it to classify inserted, updated, and deleted rows.
- `CROSS JOIN` returns a Cartesian product; use it only when every combination is intended.
- Self join joins a table to itself, such as employee-to-manager when both are users.

## Aggregate, GROUP BY, HAVING, and CASE

`COUNT`, `SUM`, `AVG`, `MIN`, and `MAX` summarize rows. `GROUP BY` defines one result group per category. `WHERE` filters rows before grouping; `HAVING` filters groups after aggregation.

`CASE` adds conditional values, such as open-ticket counts. It is an expression, not procedural control flow.

## Window functions

Window functions preserve detail rows while computing across a related window:

- `ROW_NUMBER`: unique sequence; ties still receive different numbers.
- `RANK`: ties share rank and leave gaps afterward.
- `DENSE_RANK`: ties share rank without gaps.
- `PARTITION BY`: restarts the calculation per category.
- Window `ORDER BY`: defines sequence inside each partition; it does not order the final result set.

The lab uses a CTE plus `ROW_NUMBER() = 1` to return the newest ticket in each category.

## Views

`vw_OpenTicketSummary` stores a reusable query, not copied result data. Benefits are abstraction, permission boundaries, and consistent reporting logic. A normal view does not guarantee faster execution. Indexed views have strict requirements and add write cost.

## Stored procedures

`usp_GetTicketPage` validates pagination, returns total count, and uses `OFFSET/FETCH`. Parameters are not string-concatenated SQL, which prevents injection in this procedure.

`usp_AssignTicket` demonstrates a transaction, role validation, `rowversion`, `@@ROWCOUNT`, `TRY/CATCH`, rollback, and `THROW`. The application itself keeps writes in EF/domain services; the procedure is an interview alternative, not a second application write path.

Stored procedures can centralize database logic and permissions but can also split business rules across two codebases. Use them for a measured reason, not automatically.

## Triggers

`trg_Tickets_Audit` is set-based: it handles multiple rows through `inserted` and `deleted`. It does not assume one affected row.

Triggers are automatic and difficult for callers to bypass, but they hide work, complicate debugging, and add write latency. Keep them small. The audit table deliberately has no ticket foreign key so a ticket deletion can retain history.

## Transactions

ACID:

- Atomicity: all work commits or rolls back.
- Consistency: constraints and rules remain valid.
- Isolation: concurrent work has defined visibility.
- Durability: committed data survives failures.

`SET XACT_ABORT ON` rolls back on many runtime errors. `TRY/CATCH` checks `XACT_STATE()` before rollback and uses `THROW;` to preserve the original database error.

Isolation levels trade consistency for concurrency. `READ COMMITTED` is common. Snapshot-based isolation reduces reader/writer blocking by using row versions. Serializable provides strongest range protection with more blocking.

## Indexes

The lab adds an agent-queue index on `(AssignedToUserId, Status, UpdatedAtUtc DESC)` and includes display columns. Key columns support filtering/order; included columns can cover a query without widening the search key.

Indexes accelerate reads but consume storage and make inserts/updates/deletes more expensive. Column order matters. An index starting with `AssignedToUserId` does not efficiently support a query filtering only by `Status`.

Use the actual execution plan and `SET STATISTICS IO, TIME ON` before claiming an optimization. Avoid functions on indexed predicates when they make the query non-SARGable.

## Interview questions

1. `WHERE` versus `HAVING`?
2. Clustered versus nonclustered index?
3. Why can too many indexes hurt?
4. Primary key versus unique key?
5. `DELETE` versus `TRUNCATE` versus `DROP`?
6. CTE versus temporary table?
7. `ROW_NUMBER`, `RANK`, and `DENSE_RANK`?
8. What is a covering index?
9. Optimistic versus pessimistic concurrency?
10. Why must triggers be set-based?
11. What causes a deadlock, and how do you reduce it?
12. Normalization versus denormalization?

## Query challenges

1. Return categories with more than five open tickets.
2. Return the second-highest priority ticket per category.
3. Return users who created tickets but never commented.
4. Return tickets with no assignee using `LEFT JOIN`.
5. Return a running ticket count by creation date.
6. Return the latest comment for every ticket.
7. Find duplicate normalized emails.
8. Pivot ticket counts into one column per status.
9. Delete duplicate audit rows while retaining the smallest ID.
10. Design an index for an agent's open-ticket queue and justify column order.

## Common mistakes

- Using `SELECT *` in stable API/report contracts.
- Filtering an outer-joined table in `WHERE` and accidentally converting it to an inner join.
- Using `HAVING` when a row-level `WHERE` can reduce work first.
- Running row-by-row trigger logic.
- Omitting deterministic ordering from pagination or window functions.
- Assuming an index is always used or always improves performance.
- Concatenating user input into SQL.
- Leaving a transaction open in an error path.
