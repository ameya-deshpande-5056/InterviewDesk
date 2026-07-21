using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Application.Abstractions;

public interface ITicketNumberGenerator
{
    TicketNumber Create();
}
