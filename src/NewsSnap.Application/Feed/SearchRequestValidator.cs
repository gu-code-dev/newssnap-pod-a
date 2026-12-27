using FluentValidation;

namespace NewsSnap.Application.Feed;

public sealed class SearchRequestValidator : AbstractValidator<SearchRequest>
{
    public SearchRequestValidator()
    {
        RuleFor(x => x.Q).Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(FeedLimits.MaxQueryLength)
            .Must(q => SearchTerms.Build(q) is not null)
            .WithMessage("Enter at least one searchable word.");
        RuleFor(x => x.Limit).InclusiveBetween(1, FeedLimits.MaxPageSize);
        RuleFor(x => x.Lang).Matches(FeedLimits.LanguagePattern);
    }
}