using InterviewDesk.Domain.Common;

namespace InterviewDesk.Domain.Tickets;

public sealed class TicketCategory : Entity
{
    public const int NameMaxLength = 100;

    private TicketCategory()
    {
    }

    private TicketCategory(string? name)
    {
        Name = Guard.Required(name, nameof(name), NameMaxLength);
    }

    public string Name { get; private set; } = string.Empty;

    public static TicketCategory Create(string? name)
    {
        return new TicketCategory(name);
    }
}
