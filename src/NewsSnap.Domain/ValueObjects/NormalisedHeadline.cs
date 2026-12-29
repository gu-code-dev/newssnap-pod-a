
using System.Text;
using System.Text.RegularExpressions;

namespace NewsSnap.Domain.ValueObjects;

public sealed record NormalisedHeadline
{
    public string Value { get; }

    private NormalisedHeadline(string value)
    {
        Value = value;
    }

    public static NormalisedHeadline Create(string input)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input);

        var normalised = input
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();

        normalised = Regex.Replace(normalised, @"\p{P}+", " ");
        normalised = Regex.Replace(normalised, @"\s+", " ").Trim();

        return new NormalisedHeadline(normalised);
    }
}