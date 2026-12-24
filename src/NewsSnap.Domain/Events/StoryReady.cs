namespace NewsSnap.Domain.Events;

public sealed record StoryReady(Guid StoryId, int ArticleCount, DateTimeOffset OccurredAt)
    : IDomainEvent;