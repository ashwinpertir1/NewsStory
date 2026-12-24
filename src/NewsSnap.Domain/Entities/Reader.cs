namespace NewsSnap.Domain.Entities;

public sealed class Reader : Entity
{
    public string DisplayName { get; private set; }
    public string PreferredLanguage { get; private set; }

    private Reader(string displayName, string preferredLanguage)
    {
        DisplayName = displayName;
        PreferredLanguage = preferredLanguage;
    }

    public static Reader Create(string displayName, string preferredLanguage)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        if (string.IsNullOrWhiteSpace(preferredLanguage))
            throw new ArgumentException("Language is required.", nameof(preferredLanguage));

        return new Reader(displayName.Trim(), preferredLanguage.Trim().ToLowerInvariant());
    }

    public void ChangeLanguage(string language)
    {
        if (string.IsNullOrWhiteSpace(language))
            throw new ArgumentException("Language is required.", nameof(language));

        PreferredLanguage = language.Trim().ToLowerInvariant();
    }
}