namespace NewsSnap.Domain.Exceptions;

public sealed class FeedUnavailableException : Exception
{
    public string SourceName { get; }

    public FeedUnavailableException(string sourceName)
        : base($"The feed for source '{sourceName}' is unavailable.")
    {
        SourceName = sourceName;
    }
}