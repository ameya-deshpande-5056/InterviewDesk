using InterviewDesk.Domain.Common;

namespace InterviewDesk.Domain.Tickets;

public sealed class Ticket : Entity
{
    public const int DescriptionMaxLength = 4_000;
    public const int TitleMaxLength = 200;

    private readonly List<TicketComment> _comments = [];

    private Ticket()
    {
    }

    private Ticket(
        TicketNumber number,
        string? title,
        string? description,
        TicketPriority priority,
        Guid categoryId,
        Guid createdByUserId,
        DateTimeOffset createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(number.Value))
        {
            throw new ArgumentException("Ticket number is required.", nameof(number));
        }

        Number = number;
        Title = Guard.Required(title, nameof(title), TitleMaxLength);
        Description = Guard.Required(description, nameof(description), DescriptionMaxLength);
        Priority = Guard.Defined(priority, nameof(priority));
        CategoryId = Guard.NotEmpty(categoryId, nameof(categoryId));
        CreatedByUserId = Guard.NotEmpty(createdByUserId, nameof(createdByUserId));
        CreatedAtUtc = Guard.Utc(createdAtUtc, nameof(createdAtUtc));
        UpdatedAtUtc = CreatedAtUtc;
        Status = TicketStatus.New;
    }

    public event EventHandler<TicketStatusChangedEventArgs>? StatusChanged;

    public TicketNumber Number { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public TicketPriority Priority { get; private set; }

    public TicketStatus Status { get; private set; }

    public Guid CategoryId { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public Guid? AssignedToUserId { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<TicketComment> Comments => _comments.AsReadOnly();

    public static Ticket Create(
        TicketNumber number,
        string? title,
        string? description,
        TicketPriority priority,
        Guid categoryId,
        Guid createdByUserId,
        DateTimeOffset createdAtUtc)
    {
        return new Ticket(number, title, description, priority, categoryId, createdByUserId, createdAtUtc);
    }

    public void AssignTo(Guid supportAgentId, DateTimeOffset assignedAtUtc)
    {
        AssignedToUserId = Guard.NotEmpty(supportAgentId, nameof(supportAgentId));
        UpdatedAtUtc = Guard.UtcNotBefore(assignedAtUtc, UpdatedAtUtc, nameof(assignedAtUtc));
    }

    public void UpdateDetails(
        string? title,
        string? description,
        TicketPriority priority,
        Guid categoryId,
        DateTimeOffset updatedAtUtc)
    {
        Title = Guard.Required(title, nameof(title), TitleMaxLength);
        Description = Guard.Required(description, nameof(description), DescriptionMaxLength);
        Priority = Guard.Defined(priority, nameof(priority));
        CategoryId = Guard.NotEmpty(categoryId, nameof(categoryId));
        UpdatedAtUtc = Guard.UtcNotBefore(updatedAtUtc, UpdatedAtUtc, nameof(updatedAtUtc));
    }

    public TicketComment AddComment(Guid authorId, string? body, DateTimeOffset createdAtUtc)
    {
        var commentTime = Guard.UtcNotBefore(createdAtUtc, UpdatedAtUtc, nameof(createdAtUtc));
        var comment = new TicketComment(Id, authorId, body, commentTime);
        _comments.Add(comment);
        UpdatedAtUtc = comment.CreatedAtUtc;
        return comment;
    }

    public void ChangeStatus(TicketStatus newStatus, DateTimeOffset changedAtUtc)
    {
        if (!CanTransition(Status, newStatus))
        {
            throw new InvalidOperationException($"Cannot change ticket status from {Status} to {newStatus}.");
        }

        var changedAt = Guard.UtcNotBefore(changedAtUtc, UpdatedAtUtc, nameof(changedAtUtc));
        var change = new TicketStatusChange(Status, newStatus, changedAt);

        Status = newStatus;
        UpdatedAtUtc = changedAt;
        StatusChanged?.Invoke(this, new TicketStatusChangedEventArgs(change));
    }

    public TimeSpan GetResolutionTarget()
    {
        return Priority switch
        {
            TicketPriority.Critical => TimeSpan.FromHours(4),
            TicketPriority.High => TimeSpan.FromHours(8),
            TicketPriority.Medium => TimeSpan.FromHours(24),
            TicketPriority.Low => TimeSpan.FromHours(72),
            _ => throw new InvalidOperationException($"Unsupported priority: {Priority}.")
        };
    }

    private static bool CanTransition(TicketStatus currentStatus, TicketStatus newStatus)
    {
        return (currentStatus, newStatus) switch
        {
            (TicketStatus.New, TicketStatus.InProgress) => true,
            (TicketStatus.InProgress, TicketStatus.Resolved) => true,
            (TicketStatus.Resolved, TicketStatus.InProgress) => true,
            (TicketStatus.Resolved, TicketStatus.Closed) => true,
            _ => false
        };
    }
}
