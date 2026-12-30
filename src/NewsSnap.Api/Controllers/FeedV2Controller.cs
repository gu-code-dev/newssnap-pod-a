using FluentValidation;

using Microsoft.AspNetCore.Mvc;

using NewsSnap.Application.Feed;

namespace NewsSnap.Api.Controllers;

[ApiController]
[Route("api/v2")]
public sealed class FeedV2Controller(
    IFeedService service,
    IValidator<FeedRequest> validator) : ControllerBase
{
    [HttpGet("feed")]
    [ProducesResponseType<FeedPageV2Dto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetFeed([FromQuery] FeedRequest request, CancellationToken ct)
    {
        var result = await validator.ValidateAsync(request, ct);
        if (!result.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(result.ToDictionary()));
        }

        var page = await service.GetFeedAsync(request, ct);
        return Ok(FeedPageV2Dto.From(page));
    }
}