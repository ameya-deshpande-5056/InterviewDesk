using System.ComponentModel.DataAnnotations;
using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Api.Contracts.Tickets;

public sealed record CreateTicketRequest(
    [property: Required, StringLength(Ticket.TitleMaxLength)] string? Title,
    [property: Required, StringLength(Ticket.DescriptionMaxLength)] string? Description,
    [property: EnumDataType(typeof(TicketPriority))] TicketPriority Priority,
    Guid CategoryId,
    Guid CreatedByUserId);
