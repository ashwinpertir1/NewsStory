using System.Text.Json;

using NewsSnap.DataGen.Models;
using NewsSnap.DataGen.Services;

string command = args.Length > 0 ? args[0].ToLowerInvariant() : "readers";
int seed = 42;

for (int i = 0; i < args.Length - 1; i++)
{
    if (args[i] == "--seed" && int.TryParse(args[i + 1], out int parsedSeed))
    {
        seed = parsedSeed;
    }
}

switch (command)
{
    case "readers":
        List<Reader> readers = ReaderGenerator.Generate(seed);

        // Replace with real article IDs if your generator/repo loads them from elsewhere
        List<int> articleIds = Enumerable.Range(1, 50).ToList();
        List<ReaderInteraction> interactions =
            ReaderGenerator.GenerateInteractions(seed, readers, articleIds);

        Directory.CreateDirectory("data/generated");

        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(
            "data/generated/readers.json",
            JsonSerializer.Serialize(readers, options));
        File.WriteAllText(
            "data/generated/interactions.json",
            JsonSerializer.Serialize(interactions, options));

        Console.WriteLine($"Generated {readers.Count} readers and {interactions.Count} interactions using seed {seed}.");
        break;

    case "pairs":
        string inputPath = GetOption(args, "--input") ?? Path.Combine("data", "articles.json");
        int maxPairs = int.TryParse(GetOption(args, "--max-pairs"), out int parsedMax) ? parsedMax : 500;
        string outputPath = Path.Combine("data", "pairs.csv");

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Article input not found at '{inputPath}'.");
            Environment.ExitCode = 1;
            break;
        }

        string json = File.ReadAllText(inputPath);
        var articles = JsonSerializer.Deserialize<List<ArticleRecord>>(json) ?? [];
        int exportedCount = ArticlePairExporter.ExportPairsCsv(articles, outputPath, maxPairs, seed);

        Console.WriteLine($"Exported {exportedCount} article pairs to {Path.GetFullPath(outputPath)}.");
        break;

    default:
        Console.Error.WriteLine($"NewsSnap.DataGen: '{command}' is not implemented yet. See ISSUES_TRACKER.md.");
        Environment.ExitCode = 1;
        break;
}

static string? GetOption(string[] args, string name)
{
    for (int i = 0; i < args.Length - 1; i++)
    {
        if (args[i].Equals(name, StringComparison.OrdinalIgnoreCase))
        {
            return args[i + 1];
        }
    }
    return null;
}