using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Application.Tickets;

public sealed record CreateTicketCommand(
    string? Title,
    string? Description,
    TicketPriority Priority,
    Guid CategoryId,
    Guid CreatedByUserId);
