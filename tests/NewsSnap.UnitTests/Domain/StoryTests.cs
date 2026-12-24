using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;
using NewsSnap.Domain.Events;
using NewsSnap.Domain.Exceptions;

namespace NewsSnap.UnitTests.Domain;

public class StoryTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 24, 10, 0, 0, TimeSpan.Zero);

    private static Article MakeArticle(string link, string title = "RBI Holds Rates!") =>
        Article.Ingest(Guid.NewGuid(), title, link, "en", Now, Now);

    [Fact]
    public void StartFrom_HoldsFirstArticle_AndIsCollecting()
    {
        var article = MakeArticle("https://outlet-a.com/rbi");

        var story = Story.StartFrom(article);

        Assert.Single(story.Articles);
        Assert.Equal(StoryStatus.Collecting, story.Status);
        Assert.Equal(article.Headline, story.Headline);
    }

    [Fact]
    public void AddArticle_FromTwoSources_ListsTwoSources()
    {
        var story = Story.StartFrom(MakeArticle("https://outlet-a.com/rbi", "RBI Holds Rates!"));

        story.AddArticle(MakeArticle("https://outlet-b.com/rbi", "rbi holds rates"));

        Assert.Equal(2, story.Articles.Count);
        Assert.Equal(2, story.SourceIds.Count);
    }

    [Theory]
    [InlineData("https://outlet-a.com/rbi", "https://outlet-a.com/rbi")]
    [InlineData("https://outlet-a.com/rbi", "HTTPS://OUTLET-A.COM/rbi")]
    public void AddArticle_WithSameLink_Throws(string firstLink, string secondLink)
    {
        var story = Story.StartFrom(MakeArticle(firstLink));

        Assert.Throws<DuplicateArticleException>(() => story.AddArticle(MakeArticle(secondLink)));
        Assert.Single(story.Articles);
    }

    [Fact]
    public void AddArticle_WhenStoryIsReady_Throws()
    {
        var story = Story.StartFrom(MakeArticle("https://outlet-a.com/rbi"));
        story.MarkReady(Now);

        Assert.Throws<InvalidOperationException>(
            () => story.AddArticle(MakeArticle("https://outlet-b.com/rbi")));
    }

    [Fact]
    public void MarkReady_RaisesStoryReady_WithArticleCount()
    {
        var story = Story.StartFrom(MakeArticle("https://outlet-a.com/rbi"));
        story.AddArticle(MakeArticle("https://outlet-b.com/rbi"));

        story.MarkReady(Now);

        var ready = Assert.IsType<StoryReady>(Assert.Single(story.DomainEvents));
        Assert.Equal(story.Id, ready.StoryId);
        Assert.Equal(2, ready.ArticleCount);
        Assert.Equal(StoryStatus.Ready, story.Status);
    }

    [Fact]
    public void MarkReady_Twice_Throws()
    {
        var story = Story.StartFrom(MakeArticle("https://outlet-a.com/rbi"));
        story.MarkReady(Now);

        Assert.Throws<InvalidOperationException>(() => story.MarkReady(Now));
    }
}