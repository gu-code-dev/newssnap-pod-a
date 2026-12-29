using FluentValidation;

namespace NewsSnap.Application.Feed;

public sealed class FeedRequestValidator : AbstractValidator<FeedRequest>
{
    public FeedRequestValidator()
    {
        RuleFor(x => x.PageSize).InclusiveBetween(1, FeedLimits.MaxPageSize);
        RuleFor(x => x.Category).MaximumLength(FeedLimits.MaxCategoryLength);
        RuleFor(x => x.Lang).Matches(FeedLimits.LanguagePattern);
        RuleFor(x => x.Cursor)
            .Must(c => FeedCursor.TryDecode(c, out _))
            .When(x => x.Cursor is not null)
            .WithMessage("Cursor is not valid.");
    }
}