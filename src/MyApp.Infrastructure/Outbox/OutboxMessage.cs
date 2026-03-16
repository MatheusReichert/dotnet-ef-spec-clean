using System.Text.Json;
using MyApp.Domain.Events;

namespace MyApp.Infrastructure.Outbox;

public class OutboxMessage
{
    public Guid Id { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTime OccurredAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }

    private OutboxMessage() { }

    public static OutboxMessage From(IDomainEvent @event) => new()
    {
        Id = Guid.NewGuid(),
        Type = @event.GetType().AssemblyQualifiedName!,
        Payload = JsonSerializer.Serialize(@event, @event.GetType()),
        OccurredAt = DateTime.UtcNow
    };

    public IDomainEvent? Deserialize()
    {
        var type = System.Type.GetType(Type);
        if (type is null) return null;
        return JsonSerializer.Deserialize(Payload, type) as IDomainEvent;
    }

    public void MarkProcessed() => ProcessedAt = DateTime.UtcNow;
}
