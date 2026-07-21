using InterviewDesk.Domain.Common;

namespace InterviewDesk.Domain.Tickets;

public readonly record struct TicketNumber
{
    private readonly string? _value;

    public const int MaxLength = 20;

    public TicketNumber(string value)
    {
        _value = Guard.Required(value, nameof(value), MaxLength).ToUpperInvariant();
    }

    public string Value => _value ?? string.Empty;

    public override string ToString()
    {
        return Value;
    }
}
