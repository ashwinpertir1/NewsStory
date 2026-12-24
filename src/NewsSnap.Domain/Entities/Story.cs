
using NewsSnap.Domain.Enums;
using NewsSnap.Domain.Events;
using NewsSnap.Domain.Exceptions;
using NewsSnap.Domain.ValueObjects;

namespace NewsSnap.Domain.Entities;

public sealed class Story : Entity
{
    private readonly List<Article> _articles = new();

    public NormalisedHeadline Headline { get; private set; }

    public Guid? CategoryId { get; private set; }

    public StoryStatus Status { get; private set; }

    public IReadOnlyList<Article> Articles => _articles.AsReadOnly();

    public IReadOnlyList<Guid> SourceIds =>
        _articles.Select(a => a.SourceId).Distinct().ToList();

    private Story(NormalisedHeadline headline)
    {
        Headline = headline;
        Status = StoryStatus.Collecting;
    }

    public static Story StartFrom(Article firstArticle)
    {
        ArgumentNullException.ThrowIfNull(firstArticle);

        var story = new Story(firstArticle.Headline);
        story.AddArticle(firstArticle);

        return story;
    }

    public void AddArticle(Article article)
    {
        ArgumentNullException.ThrowIfNull(article);

        if (Status == StoryStatus.Ready)
            throw new InvalidOperationException(
                "Cannot add articles to a story that is ready.");

        if (_articles.Any(a => a.Link == article.Link))
            throw new DuplicateArticleException(article.Link.ToString());

        _articles.Add(article);
    }

    public void AssignCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException(
                "Category id is required.", nameof(categoryId));

        CategoryId = categoryId;
    }

    public void MarkReady(DateTimeOffset now)
    {
        if (Status == StoryStatus.Ready)
            throw new InvalidOperationException("Story is already ready.");

        Status = StoryStatus.Ready;

        Raise(new StoryReady(Id, _articles.Count, now));
    }
}
