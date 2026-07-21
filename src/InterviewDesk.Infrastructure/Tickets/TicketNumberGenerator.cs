using InterviewDesk.Application.Abstractions;
using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Infrastructure.Tickets;

internal sealed class TicketNumberGenerator : ITicketNumberGenerator
{
    public TicketNumber Create()
    {
        return new TicketNumber($"TKT-{Guid.NewGuid():N}"[..16]);
    }
}
