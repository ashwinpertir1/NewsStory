using NewsSnap.Domain.Enums;
using NewsSnap.Domain.Exceptions;

namespace NewsSnap.Domain.Entities;

public sealed class Source : Entity
{
    public string Name { get; private set; }
    public Uri FeedUrl { get; private set; }
    public string Language { get; private set; }
    public SourceHealth Health { get; private set; }

    private Source(string name, Uri feedUrl, string language)
    {
        Name = name;
        FeedUrl = feedUrl;
        Language = language;
        Health = SourceHealth.Healthy;
    }

    public static Source Create(string name, string feedUrl, string language)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Source name is required.", nameof(name));

        if (!Uri.TryCreate(feedUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new ArgumentException("Feed URL must be an http or https link.", nameof(feedUrl));

        if (string.IsNullOrWhiteSpace(language))
            throw new ArgumentException("Language is required.", nameof(language));

        return new Source(name.Trim(), uri, language.Trim().ToLowerInvariant());
    }

    public void MarkHealthy() => Health = SourceHealth.Healthy;
    public void MarkDegraded() => Health = SourceHealth.Degraded;
    public void MarkUnavailable() => Health = SourceHealth.Unavailable;

    public void EnsureAvailable()
    {
        if (Health == SourceHealth.Unavailable)
            throw new FeedUnavailableException(Name);
    }
}