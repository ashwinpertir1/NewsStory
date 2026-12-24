using System.Text;

using NewsSnap.DataGen.Models;

namespace NewsSnap.DataGen.Services;

public static class ArticlePairExporter
{
    public static int ExportPairsCsv(
        IReadOnlyList<ArticleRecord> articles,
        string outputPath = "data/pairs.csv",
        int maxPairs = 500,
        int seed = 42)
    {
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Build all unique unordered pairs (i < j)
        var pairs = new List<(ArticleRecord First, ArticleRecord Second)>();
        for (int i = 0; i < articles.Count; i++)
        {
            for (int j = i + 1; j < articles.Count; j++)
            {
                pairs.Add((articles[i], articles[j]));
            }
        }

        // Deterministic sampling when total combinations exceed maxPairs
        if (maxPairs > 0 && pairs.Count > maxPairs)
        {
            var rng = new Random(seed);
            for (int i = pairs.Count - 1; i > 0; i--)
            {
                int swapIdx = rng.Next(i + 1);
                (pairs[i], pairs[swapIdx]) = (pairs[swapIdx], pairs[i]);
            }
            pairs = pairs.Take(maxPairs).ToList();
        }

        var sb = new StringBuilder();
        sb.AppendLine("article_id_1,article_id_2,headline_1,headline_2,label");

        foreach (var (first, second) in pairs)
        {
            sb.Append(first.Id).Append(',')
              .Append(second.Id).Append(',')
              .Append(EscapeCsv(first.Headline)).Append(',')
              .Append(EscapeCsv(second.Headline)).Append(',')
              .AppendLine(); // trailing comma leaves `label` empty
        }

        File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
        return pairs.Count;
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}