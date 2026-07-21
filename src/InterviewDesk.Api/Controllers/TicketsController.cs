using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Asp.Versioning;
using InterviewDesk.Api.Contracts.Tickets;
using InterviewDesk.Application.Abstractions;
using InterviewDesk.Application.Common;
using InterviewDesk.Application.Tickets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace InterviewDesk.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Authorize]
[Route("api/tickets")]
public sealed class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    [ProducesResponseType<PagedResult<TicketListItem>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<TicketListItem>>> GetPage(
        [FromQuery] TicketQueryParameters query,
        CancellationToken cancellationToken)
    {
        return Ok(await _ticketService.GetPageAsync(
            query.PageNumber,
            query.PageSize,
            query.Status,
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<TicketDetails>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDetails>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.GetByIdAsync(id, cancellationToken);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    [HttpPost]
    [ProducesResponseType<TicketDetails>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TicketDetails>> Create(
        CreateTicketRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.CreateAsync(
            new CreateTicketCommand(
                request.Title,
                request.Description,
                request.Priority,
                request.CategoryId,
                GetUserId()),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SupportAgent,Administrator")]
    [ProducesResponseType<TicketDetails>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDetails>> Update(
        Guid id,
        UpdateTicketRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.UpdateAsync(
            new UpdateTicketCommand(
                id,
                request.Title,
                request.Description,
                request.Priority,
                request.CategoryId,
                request.RowVersion),
            cancellationToken);

        return ticket is null ? NotFound() : Ok(ticket);
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "SupportAgent,Administrator")]
    [ProducesResponseType<TicketDetails>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDetails>> ChangeStatus(
        Guid id,
        ChangeTicketStatusRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.ChangeStatusAsync(
            new ChangeTicketStatusCommand(id, request.Status, request.RowVersion),
            cancellationToken);

        return ticket is null ? NotFound() : Ok(ticket);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        [FromQuery, Required] string? rowVersion,
        CancellationToken cancellationToken)
    {
        return await _ticketService.DeleteAsync(id, rowVersion, cancellationToken)
            ? NoContent()
            : NotFound();
    }

    private Guid GetUserId()
    {
        return Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? userId
            : throw new InvalidOperationException("The authenticated user identifier is invalid.");
    }
}
