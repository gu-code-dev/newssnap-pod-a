using FluentValidation;
using FluentValidation.Results;

using Microsoft.AspNetCore.Mvc;

using NewsSnap.Application.Feed;

namespace NewsSnap.Api.Controllers;

[ApiController]
[Route("api/v1")]
public sealed class FeedController(
    IFeedService service,
    IValidator<FeedRequest> feedValidator,
    IValidator<SearchRequest> searchValidator) : ControllerBase
{
    /// <summary>Gets a page of the news feed.</summary>
    /// <response code="200">A page of stories.</response>
    /// <response code="400">The query values are invalid.</response>
    [HttpGet("feed")]
    [ProducesResponseType<FeedPageDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetFeed([FromQuery] FeedRequest request, CancellationToken ct)
    {
        var result = await feedValidator.ValidateAsync(request, ct);
        return result.IsValid ? Ok(await service.GetFeedAsync(request, ct)) : Invalid(result);
    }

    /// <summary>Searches stories by text.</summary>
    /// <response code="200">The matching stories.</response>
    /// <response code="400">The query values are invalid.</response>
    [HttpGet("search")]
    [ProducesResponseType<IReadOnlyList<StorySummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search([FromQuery] SearchRequest request, CancellationToken ct)
    {
        var result = await searchValidator.ValidateAsync(request, ct);
        return result.IsValid ? Ok(await service.SearchAsync(request, ct)) : Invalid(result);
    }

    /// <summary>Gets one story by its ID.</summary>
    /// <response code="200">The story.</response>
    /// <response code="404">No story has this ID.</response>
    [HttpGet("stories/{id:guid}")]
    [ProducesResponseType<StoryDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var story = await service.GetByIdAsync(id, ct);
        return story is null
            ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Story not found")
            : Ok(story);
    }

    private ActionResult Invalid(ValidationResult result) =>
        ValidationProblem(new ValidationProblemDetails(result.ToDictionary()));
}