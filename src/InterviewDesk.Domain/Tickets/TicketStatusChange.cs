namespace InterviewDesk.Domain.Tickets;

public sealed record TicketStatusChange(
    TicketStatus PreviousStatus,
    TicketStatus CurrentStatus,
    DateTimeOffset ChangedAtUtc);
