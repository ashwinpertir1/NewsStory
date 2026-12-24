using NewsSnap.Domain.Events;
using NewsSnap.Domain.ValueObjects;

namespace NewsSnap.Domain.Entities;

public sealed class Article : Entity
{
    public Guid SourceId { get; private set; }
    public string Title { get; private set; }
    public NormalisedHeadline Headline { get; private set; }
    public Uri Link { get; private set; }
    public string Language { get; private set; }
    public DateTimeOffset PublishedAt { get; private set; }

    private Article(Guid sourceId, string title, NormalisedHeadline headline,
                    Uri link, string language, DateTimeOffset publishedAt)
    {
        SourceId = sourceId;
        Title = title;
        Headline = headline;
        Link = link;
        Language = language;
        PublishedAt = publishedAt;
    }

    public static Article Ingest(Guid sourceId, string title, string link, string language,
                                 DateTimeOffset publishedAt, DateTimeOffset ingestedAt)
    {
        if (sourceId == Guid.Empty)
            throw new ArgumentException("Source id is required.", nameof(sourceId));

        if (!Uri.TryCreate(link, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new ArgumentException("Article link must be an http or https link.", nameof(link));

        if (string.IsNullOrWhiteSpace(language))
            throw new ArgumentException("Language is required.", nameof(language));

        var headline = NormalisedHeadline.From(title);

        var article = new Article(sourceId, title.Trim(), headline, uri,
                                  language.Trim().ToLowerInvariant(), publishedAt);

        article.Raise(new ArticleIngested(article.Id, sourceId, ingestedAt));
        return article;
    }
}