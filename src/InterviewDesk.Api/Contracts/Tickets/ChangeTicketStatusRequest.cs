using System.ComponentModel.DataAnnotations;
using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Api.Contracts.Tickets;

public sealed record ChangeTicketStatusRequest(
    [EnumDataType(typeof(TicketStatus))] TicketStatus Status,
    [Required] string? RowVersion);
