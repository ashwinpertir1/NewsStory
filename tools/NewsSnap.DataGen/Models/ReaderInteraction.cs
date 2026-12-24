using NewsSnap.DataGen.Models;

namespace NewsSnap.DataGen.Generators;

public class ReaderGenerator
{
    public static List<Reader> GenerateReaders(int seed)
    {
        Random random = new Random(seed);

        string[] languages = { "en", "hi", "fr" };

        string[] categories =
        {
            "Technology", "Sports", "Business",
            "Politics", "World"
        };

        List<Reader> readers = new();

        for (int i = 1; i <= 500; i++)
        {
            readers.Add(new Reader
            {
                Id = i,
                Name = "Reader" + i,
                Language = languages[random.Next(languages.Length)],
                PreferredCategories = categories
                    .OrderBy(x => random.Next())
                    .Take(2)
                    .ToList()
            });
        }

        return readers;
    }
}