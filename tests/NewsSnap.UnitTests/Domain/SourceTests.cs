using NewsSnap.Domain.Entities;
using NewsSnap.Domain.Enums;
using NewsSnap.Domain.Exceptions;

namespace NewsSnap.UnitTests.Domain;

public class SourceTests
{
    [Fact]
    public void EnsureAvailable_WhenUnavailable_Throws()
    {
        var source = Source.Create("The Daily", "https://daily.example.com/rss", "en");
        source.MarkUnavailable();

        var ex = Assert.Throws<FeedUnavailableException>(() => source.EnsureAvailable());
        Assert.Equal("The Daily", ex.SourceName);
    }

    [Fact]
    public void EnsureAvailable_WhenDegraded_DoesNotThrow()
    {
        var source = Source.Create("The Daily", "https://daily.example.com/rss", "en");
        source.MarkDegraded();

        source.EnsureAvailable();

        Assert.Equal(SourceHealth.Degraded, source.Health);
    }
}