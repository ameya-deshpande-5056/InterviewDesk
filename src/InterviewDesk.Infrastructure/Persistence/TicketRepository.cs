using InterviewDesk.Application.Abstractions;
using InterviewDesk.Application.Common;
using InterviewDesk.Application.Tickets;
using InterviewDesk.Domain.Tickets;
using Microsoft.EntityFrameworkCore;

namespace InterviewDesk.Infrastructure.Persistence;

internal sealed class TicketRepository : ITicketRepository
{
    private readonly InterviewDeskDbContext _dbContext;

    public TicketRepository(InterviewDeskDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<TicketListItem>> GetPageAsync(
        int pageNumber,
        int pageSize,
        TicketStatus? status,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Tickets.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(ticket => ticket.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var rows = await query
            .OrderByDescending(ticket => ticket.CreatedAtUtc)
            .ThenBy(ticket => ticket.Number)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(ticket => new TicketListRow(
                ticket.Id,
                ticket.Number,
                ticket.Title,
                ticket.Priority,
                ticket.Status,
                ticket.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        var items = rows
            .Select(row => new TicketListItem(
                row.Id,
                row.Number.Value,
                row.Title,
                row.Priority,
                row.Status,
                row.CreatedAtUtc))
            .ToList();

        return new PagedResult<TicketListItem>(items, pageNumber, pageSize, totalCount);
    }

    public async Task<TicketDetails?> GetDetailsAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await _dbContext.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.Id == id)
            .Select(ticket => new TicketDetailsRow(
                ticket.Id,
                ticket.Number,
                ticket.Title,
                ticket.Description,
                ticket.Priority,
                ticket.Status,
                ticket.CategoryId,
                ticket.CreatedByUserId,
                ticket.AssignedToUserId,
                ticket.CreatedAtUtc,
                ticket.UpdatedAtUtc,
                EF.Property<byte[]>(ticket, "RowVersion"),
                ticket.Comments
                    .OrderBy(comment => comment.CreatedAtUtc)
                    .Select(comment => new TicketCommentItem(
                        comment.Id,
                        comment.AuthorId,
                        comment.Body,
                        comment.CreatedAtUtc))
                    .ToList()))
            .SingleOrDefaultAsync(cancellationToken);

        return row is null
            ? null
            : new TicketDetails(
                row.Id,
                row.Number.Value,
                row.Title,
                row.Description,
                row.Priority,
                row.Status,
                row.CategoryId,
                row.CreatedByUserId,
                row.AssignedToUserId,
                row.CreatedAtUtc,
                row.UpdatedAtUtc,
                Convert.ToBase64String(row.RowVersion),
                row.Comments);
    }

    public Task<Ticket?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Tickets.SingleOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);
    }

    public Task AddAsync(Ticket ticket, CancellationToken cancellationToken)
    {
        return _dbContext.Tickets.AddAsync(ticket, cancellationToken).AsTask();
    }

    public void Remove(Ticket ticket)
    {
        _dbContext.Tickets.Remove(ticket);
    }

    public void SetOriginalRowVersion(Ticket ticket, byte[] rowVersion)
    {
        _dbContext.Entry(ticket)
            .Property<byte[]>("RowVersion")
            .OriginalValue = rowVersion;
    }

    private sealed record TicketListRow(
        Guid Id,
        TicketNumber Number,
        string Title,
        TicketPriority Priority,
        TicketStatus Status,
        DateTimeOffset CreatedAtUtc);

    private sealed record TicketDetailsRow(
        Guid Id,
        TicketNumber Number,
        string Title,
        string Description,
        TicketPriority Priority,
        TicketStatus Status,
        Guid CategoryId,
        Guid CreatedByUserId,
        Guid? AssignedToUserId,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset UpdatedAtUtc,
        byte[] RowVersion,
        IReadOnlyList<TicketCommentItem> Comments);
}
