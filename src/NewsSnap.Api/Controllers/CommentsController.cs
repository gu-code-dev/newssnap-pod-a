using FluentValidation;

using Microsoft.AspNetCore.Mvc;

using NewsSnap.Application.Interactions;

namespace NewsSnap.Api.Controllers;

[ApiController]
[Route("api/v1/stories/{storyId:guid}/comments")]
public sealed class CommentsController(
    IInteractionService service,
    IValidator<CreateCommentRequest> validator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CommentDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        Guid storyId,
        [FromHeader(Name = "X-Reader-Id")] Guid readerId,
        CreateCommentRequest request,
        CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(
                validation.ToDictionary()));
        }

        var (outcome, comment) = await service.AddCommentAsync(
            readerId, storyId, request, ct);

        return outcome switch
        {
            InteractionOutcome.Done => CreatedAtAction(
                nameof(List), new { storyId }, comment),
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

    [HttpGet]
    [ProducesResponseType<CommentPageDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> List(
        Guid storyId,
        [FromQuery] string? cursor,
        [FromQuery] int limit,
        CancellationToken ct)
    {
        var (outcome, page) = await service.ListCommentsAsync(
            storyId, cursor, limit <= 0 ? 20 : limit, ct);

        return outcome switch
        {
            InteractionOutcome.Done => Ok(page),
            InteractionOutcome.InvalidCursor => Problem(
                title: "Invalid cursor.",
                statusCode: StatusCodes.Status400BadRequest,
                detail: "The cursor is not a value returned by a previous page."),
            _ => Problem(
                title: "Story not found.",
                statusCode: StatusCodes.Status404NotFound,
                detail: "No story exists with that id."),
        };
    }

    [HttpDelete("~/api/v1/comments/{commentId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(
        Guid commentId,
        [FromHeader(Name = "X-Role")] string? role,
        CancellationToken ct)
    {
        if (!string.Equals(role, "editor", StringComparison.OrdinalIgnoreCase))
        {
            return Problem(
                title: "Editors only.",
                statusCode: StatusCodes.Status403Forbidden,
                detail: "Only an editor can remove a comment.");
        }

        var outcome = await service.RemoveCommentAsync(commentId, ct);

        return outcome == InteractionOutcome.Done
            ? NoContent()
            : Problem(
                title: "Comment not found.",
                statusCode: StatusCodes.Status404NotFound,
                detail: "No comment exists with that id.");
    }
}
