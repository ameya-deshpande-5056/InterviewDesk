namespace InterviewDesk.Application.Tickets;

public sealed record TicketCommentItem(
    Guid Id,
    Guid AuthorId,
    string Body,
    DateTimeOffset CreatedAtUtc);
