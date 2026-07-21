using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Application.Tickets;

public sealed record TicketListItem(
    Guid Id,
    string Number,
    string Title,
    TicketPriority Priority,
    TicketStatus Status,
    DateTimeOffset CreatedAtUtc);
