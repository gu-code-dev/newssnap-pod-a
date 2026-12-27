using FluentValidation;

using NewsSnap.Domain.Entities;

namespace NewsSnap.Application.Interactions;

public sealed class CreateCommentValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty().WithMessage("Comment text is required.")
            .MaximumLength(Comment.MaxTextLength);
    }
}
