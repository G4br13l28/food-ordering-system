namespace FOS.Domain.Commons;

public abstract class BaseEvent
{
    public DateTime OccurredOn { get; protected set; } = DateTime.UtcNow;
    public Guid EventId { get; protected set; } = Guid.NewGuid();
}