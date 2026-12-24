using NewsSnap.Domain.Enums;

namespace NewsSnap.Domain.Entities;

public sealed class Interaction : Entity
{
    public Guid ReaderId { get; private set; }
    public Guid StoryId { get; private set; }
    public InteractionType Type { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }

    private Interaction(Guid readerId, Guid storyId, InteractionType type, DateTimeOffset occurredAt)
    {
        ReaderId = readerId;
        StoryId = storyId;
        Type = type;
        OccurredAt = occurredAt;
    }

    public static Interaction Record(Guid readerId, Guid storyId, InteractionType type, DateTimeOffset occurredAt)
    {
        if (readerId == Guid.Empty)
            throw new ArgumentException("Reader id is required.", nameof(readerId));

        if (storyId == Guid.Empty)
            throw new ArgumentException("Story id is required.", nameof(storyId));

        return new Interaction(readerId, storyId, type, occurredAt);
    }
}