using InterviewDesk.Application.Common;
using InterviewDesk.Application.Tickets;
using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Application.Abstractions;

public interface ITicketService
{
    Task<PagedResult<TicketListItem>> GetPageAsync(
        int pageNumber,
        int pageSize,
        TicketStatus? status,
        CancellationToken cancellationToken);

    Task<TicketDetails?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<TicketDetails> CreateAsync(CreateTicketCommand command, CancellationToken cancellationToken);

    Task<TicketDetails?> UpdateAsync(UpdateTicketCommand command, CancellationToken cancellationToken);

    Task<TicketDetails?> ChangeStatusAsync(
        ChangeTicketStatusCommand command,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        Guid id,
        string? rowVersion,
        CancellationToken cancellationToken);
}
