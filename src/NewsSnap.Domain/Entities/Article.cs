
using NewsSnap.Domain.Events;
using NewsSnap.Domain.ValueObjects;

namespace NewsSnap.Domain.Entities;

public sealed class Article : Entity
{
    public Guid SourceId { get; private set; }

    public Guid? StoryId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Extract { get; private set; } = string.Empty;

    public NormalisedHeadline Headline { get; private set; } = null!;

    public Uri Link { get; private set; } = null!;

    public string Language { get; private set; } = string.Empty;

    public DateTimeOffset PublishedAt { get; private set; }

    private Article()
    {
    }

    public Article(
        Guid sourceId,
        string title,
        string extract,
        NormalisedHeadline headline,
        Uri link,
        string language,
        DateTimeOffset publishedAt)
    {
        if (sourceId == Guid.Empty)
            throw new ArgumentException("Source id is required.", nameof(sourceId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        if (string.IsNullOrWhiteSpace(extract))
            throw new ArgumentException("Extract is required.", nameof(extract));

        ArgumentNullException.ThrowIfNull(headline);
        ArgumentNullException.ThrowIfNull(link);

        if (string.IsNullOrWhiteSpace(language))
            throw new ArgumentException("Language is required.", nameof(language));

        SourceId = sourceId;
        Title = title.Trim();
        Extract = extract.Trim();
        Headline = headline;
        Link = link;
        Language = language.Trim().ToLowerInvariant();
        PublishedAt = publishedAt;
    }

    public static Article Ingest(
        Guid sourceId,
        string title,
        string link,
        string language,
        DateTimeOffset publishedAt,
        DateTimeOffset occurredAt)
    {
        if (sourceId == Guid.Empty)
            throw new ArgumentException("Source id is required.", nameof(sourceId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        if (!Uri.TryCreate(link, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException(
                "Article link must be an HTTP or HTTPS URL.",
                nameof(link));
        }

        if (string.IsNullOrWhiteSpace(language))
            throw new ArgumentException("Language is required.", nameof(language));

        var article = new Article(
            sourceId,
            title,
            title,
            NormalisedHeadline.From(title),
            uri,
            language,
            publishedAt);

        article.Raise(
            new ArticleIngested(article.Id, sourceId, occurredAt));

        return article;
    }

    internal void AssignToStory(Guid storyId)
    {
        if (storyId == Guid.Empty)
            throw new ArgumentException("Story id is required.", nameof(storyId));

        if (StoryId.HasValue && StoryId.Value != storyId)
            throw new InvalidOperationException(
                "Article already belongs to another story.");

        StoryId = storyId;
    }
}
