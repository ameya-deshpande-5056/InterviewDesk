using System.ComponentModel.DataAnnotations;
using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Api.Contracts.Tickets;

public sealed record UpdateTicketRequest(
    [property: Required, StringLength(Ticket.TitleMaxLength)] string? Title,
    [property: Required, StringLength(Ticket.DescriptionMaxLength)] string? Description,
    [property: EnumDataType(typeof(TicketPriority))] TicketPriority Priority,
    Guid CategoryId,
    [property: Required] string? RowVersion);
