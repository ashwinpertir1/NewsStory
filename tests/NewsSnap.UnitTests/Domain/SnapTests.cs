using NewsSnap.Domain.Entities;

namespace NewsSnap.UnitTests.Domain;

public class SnapTests
{
    [Fact]
    public void Create_HindiSnap_HoldsLanguageAndText()
    {
        var storyId = Guid.NewGuid();

        var snap = Snap.Create(storyId, "HI", "आरबीआई ने ब्याज दरें स्थिर रखीं।");

        Assert.Equal(storyId, snap.StoryId);
        Assert.Equal("hi", snap.Language);
        Assert.Equal("आरबीआई ने ब्याज दरें स्थिर रखीं।", snap.Text);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyText_Throws(string text)
    {
        Assert.Throws<ArgumentException>(() => Snap.Create(Guid.NewGuid(), "hi", text));
    }
}