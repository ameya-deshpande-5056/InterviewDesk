using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Application.Tickets;

public sealed record ChangeTicketStatusCommand(
    Guid Id,
    TicketStatus Status,
    string? RowVersion);
