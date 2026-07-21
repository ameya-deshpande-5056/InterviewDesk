-- Interview practice objects and queries. Run only against a local/training database.
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'dbo.TicketAudit', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TicketAudit
    (
        Id bigint IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_TicketAudit PRIMARY KEY,
        TicketId uniqueidentifier NOT NULL,
        Action nvarchar(10) NOT NULL,
        OldStatus int NULL,
        NewStatus int NULL,
        ChangedAtUtc datetimeoffset NOT NULL
            CONSTRAINT DF_TicketAudit_ChangedAtUtc DEFAULT SYSUTCDATETIME(),
        ChangedBy sysname NOT NULL
            CONSTRAINT DF_TicketAudit_ChangedBy DEFAULT SUSER_SNAME(),
        CONSTRAINT CK_TicketAudit_Action CHECK (Action IN (N'INSERT', N'UPDATE', N'DELETE'))
    );

    CREATE INDEX IX_TicketAudit_TicketId_ChangedAtUtc
        ON dbo.TicketAudit (TicketId, ChangedAtUtc DESC);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Tickets_AssignedToUserId_Status_UpdatedAtUtc'
      AND object_id = OBJECT_ID(N'dbo.Tickets')
)
BEGIN
    CREATE INDEX IX_Tickets_AssignedToUserId_Status_UpdatedAtUtc
        ON dbo.Tickets (AssignedToUserId, Status, UpdatedAtUtc DESC)
        INCLUDE (Number, Title, Priority);
END;
GO

CREATE OR ALTER VIEW dbo.vw_OpenTicketSummary
AS
    SELECT
        category.Id AS CategoryId,
        category.Name AS CategoryName,
        ticket.Status,
        COUNT_BIG(*) AS TicketCount,
        MIN(ticket.CreatedAtUtc) AS OldestCreatedAtUtc,
        MAX(ticket.UpdatedAtUtc) AS LatestUpdatedAtUtc
    FROM dbo.TicketCategories AS category
    INNER JOIN dbo.Tickets AS ticket
        ON ticket.CategoryId = category.Id
    WHERE ticket.Status IN (1, 2)
    GROUP BY category.Id, category.Name, ticket.Status;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GetTicketPage
    @PageNumber int = 1,
    @PageSize int = 20,
    @Status int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 OR @PageSize NOT BETWEEN 1 AND 100
        THROW 50001, 'Invalid pagination values.', 1;

    SELECT COUNT(*) AS TotalCount
    FROM dbo.Tickets AS ticket
    WHERE @Status IS NULL OR ticket.Status = @Status;

    SELECT
        ticket.Id,
        ticket.Number,
        ticket.Title,
        ticket.Priority,
        ticket.Status,
        category.Name AS CategoryName,
        creator.FullName AS CreatedBy,
        assignee.FullName AS AssignedTo,
        ticket.CreatedAtUtc,
        ticket.UpdatedAtUtc
    FROM dbo.Tickets AS ticket
    INNER JOIN dbo.TicketCategories AS category
        ON category.Id = ticket.CategoryId
    INNER JOIN dbo.Users AS creator
        ON creator.Id = ticket.CreatedByUserId
    LEFT JOIN dbo.Users AS assignee
        ON assignee.Id = ticket.AssignedToUserId
    WHERE @Status IS NULL OR ticket.Status = @Status
    ORDER BY ticket.CreatedAtUtc DESC, ticket.Number
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_AssignTicket
    @TicketId uniqueidentifier,
    @SupportAgentId uniqueidentifier,
    @ExpectedRowVersion varbinary(8)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Users
            WHERE Id = @SupportAgentId
              AND Role IN (2, 3)
        )
            THROW 50002, 'Assignee must be a support agent or administrator.', 1;

        UPDATE dbo.Tickets
        SET AssignedToUserId = @SupportAgentId,
            UpdatedAtUtc = SYSUTCDATETIME()
        WHERE Id = @TicketId
          AND RowVersion = @ExpectedRowVersion;

        IF @@ROWCOUNT = 0
            THROW 50003, 'Ticket was missing or changed by another transaction.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER TRIGGER dbo.trg_Tickets_Audit
ON dbo.Tickets
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.TicketAudit (TicketId, Action, OldStatus, NewStatus)
    SELECT
        COALESCE(insertedRow.Id, deletedRow.Id),
        CASE
            WHEN insertedRow.Id IS NOT NULL AND deletedRow.Id IS NULL THEN N'INSERT'
            WHEN insertedRow.Id IS NOT NULL AND deletedRow.Id IS NOT NULL THEN N'UPDATE'
            ELSE N'DELETE'
        END,
        deletedRow.Status,
        insertedRow.Status
    FROM inserted AS insertedRow
    FULL OUTER JOIN deleted AS deletedRow
        ON deletedRow.Id = insertedRow.Id;
END;
GO

-- INNER JOIN: tickets with their required category and creator.
SELECT
    ticket.Number,
    ticket.Title,
    category.Name AS CategoryName,
    creator.FullName AS CreatedBy
FROM dbo.Tickets AS ticket
INNER JOIN dbo.TicketCategories AS category
    ON category.Id = ticket.CategoryId
INNER JOIN dbo.Users AS creator
    ON creator.Id = ticket.CreatedByUserId;

-- LEFT JOIN: include unassigned tickets.
SELECT
    ticket.Number,
    ticket.Title,
    COALESCE(assignee.FullName, N'Unassigned') AS AssignedTo
FROM dbo.Tickets AS ticket
LEFT JOIN dbo.Users AS assignee
    ON assignee.Id = ticket.AssignedToUserId;

-- Aggregate, GROUP BY, HAVING, and CASE.
SELECT
    category.Name,
    COUNT(*) AS TotalTickets,
    SUM(CASE WHEN ticket.Status IN (1, 2) THEN 1 ELSE 0 END) AS OpenTickets,
    AVG(CASE CAST(ticket.Priority AS decimal(10, 2))
        WHEN 4 THEN 4.0
        WHEN 3 THEN 3.0
        WHEN 2 THEN 2.0
        ELSE 1.0
    END) AS AveragePriorityWeight
FROM dbo.TicketCategories AS category
INNER JOIN dbo.Tickets AS ticket
    ON ticket.CategoryId = category.Id
GROUP BY category.Name
HAVING COUNT(*) >= 1;

-- Window functions: numbering and ranking without collapsing detail rows.
SELECT
    ticket.Number,
    category.Name AS CategoryName,
    ticket.Priority,
    ticket.CreatedAtUtc,
    ROW_NUMBER() OVER
        (PARTITION BY ticket.CategoryId ORDER BY ticket.CreatedAtUtc DESC) AS NewestInCategory,
    RANK() OVER
        (PARTITION BY ticket.CategoryId ORDER BY ticket.Priority DESC) AS PriorityRankWithGaps,
    DENSE_RANK() OVER
        (PARTITION BY ticket.CategoryId ORDER BY ticket.Priority DESC) AS PriorityRankWithoutGaps
FROM dbo.Tickets AS ticket
INNER JOIN dbo.TicketCategories AS category
    ON category.Id = ticket.CategoryId;

-- Newest ticket per category using a CTE and ROW_NUMBER.
WITH RankedTickets AS
(
    SELECT
        ticket.*,
        ROW_NUMBER() OVER
            (PARTITION BY ticket.CategoryId ORDER BY ticket.CreatedAtUtc DESC) AS RowNumber
    FROM dbo.Tickets AS ticket
)
SELECT Number, Title, CategoryId, CreatedAtUtc
FROM RankedTickets
WHERE RowNumber = 1;

-- Keys and constraints for the current schema.
SELECT
    tableName.name AS TableName,
    constraintName.name AS ConstraintName,
    constraintName.type_desc AS ConstraintType
FROM sys.objects AS constraintName
INNER JOIN sys.tables AS tableName
    ON tableName.object_id = constraintName.parent_object_id
WHERE constraintName.type IN ('PK', 'F', 'UQ', 'C', 'D')
ORDER BY tableName.name, constraintName.type_desc;
GO
