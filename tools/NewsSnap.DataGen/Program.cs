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

    default:
        Console.Error.WriteLine($"NewsSnap.DataGen: '{command}' is not implemented yet. See ISSUES_TRACKER.md.");
        Environment.ExitCode = 1;
        break;
}