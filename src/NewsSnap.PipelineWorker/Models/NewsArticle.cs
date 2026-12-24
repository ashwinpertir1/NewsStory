namespace NewsSnap.PipelineWorker.Models;

public class NewsArticle
{
    public int Id { get; set; }

    public string SourceName { get; set; } = "";

    public string Headline { get; set; } = "";

    public string Link { get; set; } = "";

    public DateTimeOffset PublishedAt { get; set; }

    public string Extract { get; set; } = "";

    public string Language { get; set; } = "";

    public string Category { get; set; } = "";
}