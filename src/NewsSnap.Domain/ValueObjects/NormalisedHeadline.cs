using System.Text;

namespace NewsSnap.Domain.ValueObjects;

public sealed record NormalisedHeadline
{
    public string Value { get; }

    private NormalisedHeadline(string value) => Value = value;

    public static NormalisedHeadline From(string headline)
    {
        if (string.IsNullOrWhiteSpace(headline))
            throw new ArgumentException("Headline cannot be empty.", nameof(headline));

        var text = headline.Normalize(NormalizationForm.FormC).ToLowerInvariant();

        var builder = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            builder.Append(char.IsPunctuation(ch) || char.IsSymbol(ch) ? ' ' : ch);
        }

        var words = builder.ToString()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        if (words.Length == 0)
            throw new ArgumentException("Headline has no words.", nameof(headline));

        return new NormalisedHeadline(string.Join(' ', words));
    }

    public override string ToString() => Value;
}