using NewsSnap.Domain.ValueObjects;

namespace NewsSnap.UnitTests.Domain;

public class NormalisedHeadlineTests
{
    [Theory]
    [InlineData("RBI Holds Rates!", "rbi holds rates")]
    [InlineData("rbi holds rates", "rbi holds rates")]
    [InlineData("  RBI   holds    rates  ", "rbi holds rates")]
    [InlineData("RBI holds rates, again?", "rbi holds rates again")]
    [InlineData("आरबीआई ने दरें स्थिर रखीं।", "आरबीआई ने दरें स्थिर रखीं")]
    [InlineData("  आरबीआई   ने दरें!  ", "आरबीआई ने दरें")]
    public void From_CleansCasePunctuationAndSpaces(string input, string expected)
    {
        var headline = NormalisedHeadline.From(input);

        Assert.Equal(expected, headline.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("!!! ???")]
    public void From_WhenNoWords_Throws(string input)
    {
        Assert.Throws<ArgumentException>(() => NormalisedHeadline.From(input));
    }

    [Fact]
    public void TwoHeadlines_WithSameWords_AreEqual()
    {
        var first = NormalisedHeadline.From("RBI Holds Rates!");
        var second = NormalisedHeadline.From("rbi holds rates");

        Assert.Equal(first, second);
    }
}