namespace NewsSnap.Domain.Entities;

public sealed class Snap
{
    public Guid Id { get; private set; }

    public string Language { get; private set; }

    public string Text { get; private set; }

    private Snap(string language, string text)
    {
        Id = Guid.NewGuid();
        Language = language;
        Text = text;
    }

    public static Snap Create(string language, string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(language);
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        return new Snap(language.Trim(), text.Trim());
    }
}