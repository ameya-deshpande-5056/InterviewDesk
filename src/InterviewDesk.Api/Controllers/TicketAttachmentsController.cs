using Asp.Versioning;
using InterviewDesk.Api.Contracts.Tickets;
using InterviewDesk.Api.Services;
using InterviewDesk.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterviewDesk.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Authorize]
[Route("api/tickets/{ticketId:guid}/attachments")]
public sealed class TicketAttachmentsController : ControllerBase
{
    private const long MaximumFileLength = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".png", ".jpg", ".jpeg", ".txt" };

    private readonly IFileStorage _fileStorage;
    private readonly ITicketService _ticketService;

    public TicketAttachmentsController(IFileStorage fileStorage, ITicketService ticketService)
    {
        _fileStorage = fileStorage;
        _ticketService = ticketService;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaximumFileLength)]
    [ProducesResponseType<AttachmentUploadResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AttachmentUploadResponse>> Upload(
        Guid ticketId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (await _ticketService.GetByIdAsync(ticketId, cancellationToken) is null)
        {
            return NotFound();
        }

        var extension = Path.GetExtension(file.FileName);

        if (file.Length is 0 or > MaximumFileLength || !AllowedExtensions.Contains(extension))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid file",
                Detail = "Upload a non-empty PDF, PNG, JPG, JPEG, or TXT file no larger than 5 MB."
            });
        }

        var stored = await _fileStorage.SaveAsync(file, cancellationToken);
        var response = new AttachmentUploadResponse(
            Path.GetFileName(file.FileName),
            stored.StorageName,
            file.ContentType,
            stored.Length);

        return StatusCode(StatusCodes.Status201Created, response);
    }
}
