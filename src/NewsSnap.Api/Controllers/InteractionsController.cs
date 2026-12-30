using Microsoft.AspNetCore.Mvc;

using NewsSnap.Application.Interactions;

namespace NewsSnap.Api.Controllers;

[ApiController]
[Route("api/v1/stories/{storyId:guid}")]
public sealed class InteractionsController(IInteractionService service) : ControllerBase
{
    [HttpPost("like")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Like(
        Guid storyId,
        [FromHeader(Name = "X-Reader-Id")] Guid readerId,
        CancellationToken ct) =>
        ToResult(await service.SetLikeAsync(readerId, storyId, true, ct));

    [HttpDelete("like")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Unlike(
        Guid storyId,
        [FromHeader(Name = "X-Reader-Id")] Guid readerId,
        CancellationToken ct) =>
        ToResult(await service.SetLikeAsync(readerId, storyId, false, ct));

    [HttpPost("bookmark")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Bookmark(
        Guid storyId,
        [FromHeader(Name = "X-Reader-Id")] Guid readerId,
        CancellationToken ct) =>
        ToResult(await service.SetBookmarkAsync(readerId, storyId, true, ct));

    [HttpDelete("bookmark")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveBookmark(
        Guid storyId,
        [FromHeader(Name = "X-Reader-Id")] Guid readerId,
        CancellationToken ct) =>
        ToResult(await service.SetBookmarkAsync(readerId, storyId, false, ct));

    private IActionResult ToResult(InteractionOutcome outcome) => outcome switch
    {
        InteractionOutcome.Done => NoContent(),
        InteractionOutcome.ReaderNotFound => Problem(
            title: "Reader not found.",
            statusCode: StatusCodes.Status404NotFound,
            detail: "No reader exists with the id in the X-Reader-Id header."),
        _ => Problem(
            title: "Story not found.",
            statusCode: StatusCodes.Status404NotFound,
            detail: "No story exists with that id."),
    };
}