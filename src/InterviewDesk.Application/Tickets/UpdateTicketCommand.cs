using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Application.Tickets;

public sealed record UpdateTicketCommand(
    Guid Id,
    string? Title,
    string? Description,
    TicketPriority Priority,
    Guid CategoryId,
    string? RowVersion);
