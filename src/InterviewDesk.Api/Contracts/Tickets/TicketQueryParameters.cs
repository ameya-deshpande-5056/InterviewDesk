using System.ComponentModel.DataAnnotations;
using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Api.Contracts.Tickets;

public sealed class TicketQueryParameters
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;

    [EnumDataType(typeof(TicketStatus))]
    public TicketStatus? Status { get; init; }
}
