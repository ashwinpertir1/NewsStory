using NewsSnap.DataGen.Models;

namespace NewsSnap.DataGen.Services;

public class ReaderGenerator
{
    public static List<Reader> Generate(int seed)
    {
        var random = new Random(seed);

        string[] languages =
        {
            "en", "hi", "fr"
        };

        string[] categories =
        {
            "Technology",
            "Sports",
            "Business",
            "Politics",
            "World"
        };

        var readers = new List<Reader>();

        for (int i = 1; i <= 500; i++)
        {
            readers.Add(new Reader
            {
                Id = i,
                Name = $"Reader{i}",
                Language = languages[
                    random.Next(languages.Length)],
                PreferredCategory = categories[
                    random.Next(categories.Length)]
            });
        }

        return readers;
    }

    public static List<ReaderInteraction> GenerateInteractions(
        int seed,
        List<Reader> readers,
        List<int> articleIds)
    {
        var random = new Random(seed);

        var interactions = new List<ReaderInteraction>();

        foreach (var reader in readers)
        {
            foreach (var articleId in articleIds)
            {
                if (random.NextDouble() < 0.10)
                {
                    interactions.Add(new ReaderInteraction
                    {
                        ReaderId = reader.Id,
                        ArticleId = articleId,
                        IsLiked = random.Next(2) == 1,
                        IsBookmarked = random.Next(2) == 1
                    });
                }
            }
        }

        return interactions;
    }
}

public class ReaderInteraction
{
    internal int ReaderId;
    internal int ArticleId;
    internal bool IsLiked;
    internal bool IsBookmarked;
}