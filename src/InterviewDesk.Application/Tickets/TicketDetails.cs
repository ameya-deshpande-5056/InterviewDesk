using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Application.Tickets;

public sealed record TicketDetails(
    Guid Id,
    string Number,
    string Title,
    string Description,
    TicketPriority Priority,
    TicketStatus Status,
    Guid CategoryId,
    Guid CreatedByUserId,
    Guid? AssignedToUserId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    string RowVersion,
    IReadOnlyList<TicketCommentItem> Comments);
