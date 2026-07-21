using InterviewDesk.Application.Common;
using InterviewDesk.Application.Tickets;
using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Application.Abstractions;

public interface ITicketRepository
{
    Task<PagedResult<TicketListItem>> GetPageAsync(
        int pageNumber,
        int pageSize,
        TicketStatus? status,
        CancellationToken cancellationToken);

    Task<TicketDetails?> GetDetailsAsync(Guid id, CancellationToken cancellationToken);

    Task<Ticket?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken);

    Task AddAsync(Ticket ticket, CancellationToken cancellationToken);

    void Remove(Ticket ticket);

    void SetOriginalRowVersion(Ticket ticket, byte[] rowVersion);
}
