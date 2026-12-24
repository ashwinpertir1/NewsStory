using System.ServiceModel.Syndication;
using System.Xml;

using AngleSharp.Html.Parser;

using NewsSnap.PipelineWorker.Models;

namespace NewsSnap.PipelineWorker.Services;

public class RssFeedService(HttpClient httpClient)
{
    public async Task<List<NewsArticle>> FetchAsync(
        string sourceName,
        string url,
        string language,
        string category,
        CancellationToken ct)
    {
        var articles = new List<NewsArticle>();

        using var response = await httpClient.GetAsync(
            url, ct);

        response.EnsureSuccessStatusCode();

        await using var stream =
            await response.Content.ReadAsStreamAsync(ct);

        using var reader = XmlReader.Create(stream);

        var feed = SyndicationFeed.Load(reader);

        var parser = new HtmlParser();

        foreach (var item in feed.Items)
        {
            var link = item.Links.FirstOrDefault()?.Uri?.ToString();

            if (string.IsNullOrWhiteSpace(link))
                continue;

            var html = item.Summary?.Text ?? "";

            var document = parser.ParseDocument(html);

            var cleanText = document.Body?.TextContent ?? "";

            cleanText = string.Join(
                " ",
                cleanText.Split(
                    (char[]?)null,
                    StringSplitOptions.RemoveEmptyEntries));

            var extract = cleanText.Length > 300
                ? cleanText[..300]
                : cleanText;

            articles.Add(new NewsArticle
            {
                SourceName = sourceName,
                Headline = item.Title?.Text ?? "",
                Link = link,
                PublishedAt = item.PublishDate == default
                    ? DateTimeOffset.UtcNow
                    : item.PublishDate,
                Extract = extract,
                Language = language,
                Category = category
            });
        }

        return articles;
    }
}