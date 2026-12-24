namespace NewsSnap.Domain.Exceptions;

public sealed class DuplicateArticleException : Exception
{
    public string Link { get; }

    public DuplicateArticleException(string link)
        : base($"An article with the link '{link}' is already in this story.")
    {
        Link = link;
    }
}