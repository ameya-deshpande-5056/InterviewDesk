using InterviewDesk.Domain.Common;

namespace InterviewDesk.Domain.Tickets;

public sealed class TicketComment : Entity
{
    public const int BodyMaxLength = 2_000;

    private TicketComment()
    {
    }

    internal TicketComment(Guid ticketId, Guid authorId, string? body, DateTimeOffset createdAtUtc)
    {
        TicketId = Guard.NotEmpty(ticketId, nameof(ticketId));
        AuthorId = Guard.NotEmpty(authorId, nameof(authorId));
        Body = Guard.Required(body, nameof(body), BodyMaxLength);
        CreatedAtUtc = Guard.Utc(createdAtUtc, nameof(createdAtUtc));
    }

    public Guid TicketId { get; private set; }

    public Guid AuthorId { get; private set; }

    public string Body { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; private set; }
}
