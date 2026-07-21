using System.ComponentModel.DataAnnotations;
using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Api.Contracts.Tickets;

public sealed record UpdateTicketRequest(
    [Required, StringLength(Ticket.TitleMaxLength)] string? Title,
    [Required, StringLength(Ticket.DescriptionMaxLength)] string? Description,
    [EnumDataType(typeof(TicketPriority))] TicketPriority Priority,
    Guid CategoryId,
    [Required] string? RowVersion);
