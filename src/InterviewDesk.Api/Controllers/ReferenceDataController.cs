using Asp.Versioning;
using InterviewDesk.Application.Abstractions;
using InterviewDesk.Application.ReferenceData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterviewDesk.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Authorize]
[Route("api/reference-data")]
public sealed class ReferenceDataController : ControllerBase
{
    private readonly IReferenceDataService _service;

    public ReferenceDataController(IReferenceDataService service)
    {
        _service = service;
    }

    [HttpGet("categories")]
    [ProducesResponseType<IReadOnlyList<ReferenceItem>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ReferenceItem>>> GetCategories(
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetCategoriesAsync(cancellationToken));
    }
}
