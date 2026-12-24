using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Events;

namespace NewsSnap.UnitTests.Domain;

public class ArticleTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 24, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Ingest_RaisesArticleIngested_AndNormalisesHeadline()
    {
        var sourceId = Guid.NewGuid();

        var article = Article.Ingest(sourceId, "RBI Holds Rates!", "https://outlet-a.com/rbi", "EN", Now, Now);

        var ingested = Assert.IsType<ArticleIngested>(Assert.Single(article.DomainEvents));
        Assert.Equal(article.Id, ingested.ArticleId);
        Assert.Equal(sourceId, ingested.SourceId);
        Assert.Equal("rbi holds rates", article.Headline.Value);
        Assert.Equal("en", article.Language);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not a link")]
    [InlineData("ftp://outlet-a.com/rbi")]
    public void Ingest_WithBadLink_Throws(string link)
    {
        Assert.Throws<ArgumentException>(
            () => Article.Ingest(Guid.NewGuid(), "RBI Holds Rates!", link, "en", Now, Now));
    }
}