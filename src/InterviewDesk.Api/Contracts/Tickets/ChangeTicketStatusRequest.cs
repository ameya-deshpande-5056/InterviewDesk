using System.ComponentModel.DataAnnotations;
using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Api.Contracts.Tickets;

public sealed record ChangeTicketStatusRequest(
    [property: EnumDataType(typeof(TicketStatus))] TicketStatus Status,
    [property: Required] string? RowVersion);
