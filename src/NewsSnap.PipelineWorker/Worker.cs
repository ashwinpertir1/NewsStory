using System.Text.Json;

using NewsSnap.PipelineWorker.Models;
namespace NewsSnap.PipelineWorker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var sources = await LoadSourcesAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            // Use `sources` for RSS ingestion here
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }

    private static async Task<List<RssSource>> LoadSourcesAsync(CancellationToken ct)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "config",
            "sources.json");

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"RSS sources configuration not found at '{path}'.", path);
        }

        var json = await File.ReadAllTextAsync(path, ct);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<List<RssSource>>(json, options)
               ?? new List<RssSource>();
    }
}