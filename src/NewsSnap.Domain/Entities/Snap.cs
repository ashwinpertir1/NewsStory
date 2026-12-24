namespace NewsSnap.Domain.Entities;

public sealed class Snap : Entity
{
    public Guid StoryId { get; private set; }
    public string Language { get; private set; }
    public string Text { get; private set; }

    private Snap(Guid storyId, string language, string text)
    {
        StoryId = storyId;
        Language = language;
        Text = text;
    }

    public static Snap Create(Guid storyId, string language, string text)
    {
        if (storyId == Guid.Empty)
            throw new ArgumentException("Story id is required.", nameof(storyId));

        if (string.IsNullOrWhiteSpace(language))
            throw new ArgumentException("Language is required.", nameof(language));

        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Snap text is required.", nameof(text));

        return new Snap(storyId, language.Trim().ToLowerInvariant(), text.Trim());
    }

    public void UpdateText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Snap text is required.", nameof(text));

        Text = text.Trim();
    }
}