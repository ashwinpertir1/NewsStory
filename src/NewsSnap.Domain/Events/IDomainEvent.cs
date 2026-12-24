namespace NewsSnap.Domain.Events;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}