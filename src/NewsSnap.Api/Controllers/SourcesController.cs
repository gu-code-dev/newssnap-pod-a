using Microsoft.AspNetCore.Mvc;

using NewsSnap.Application.Sources;

namespace NewsSnap.Api.Controllers;

[ApiController]
[Route("api/v1/sources")]
public sealed class SourcesController(ISourceService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<SourceDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateSourceRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(request, ct);

        if (result.Source is null)
        {
            return Problem(
                statusCode: result.IsDuplicate ? StatusCodes.Status409Conflict : StatusCodes.Status400BadRequest,
                title: result.Error);
        }

        return Created($"/api/v1/sources/{result.Source.Id}", result.Source);
    }
    [HttpPost("{id:guid}/pause")]
    public async Task<IActionResult> Pause(Guid id, CancellationToken ct) =>
    await service.PauseAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/resume")]
    public async Task<IActionResult> Resume(Guid id, CancellationToken ct) =>
        await service.ResumeAsync(id, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remove(Guid id, CancellationToken ct) =>
        await service.RemoveAsync(id, ct) ? NoContent() : NotFound();
}