namespace FinFlow.BuildingBlocks.Infrastructure.Outbox;

public sealed class OutboxMessage
{
    public long InternalId { get; private set; }

    public Guid Id { get; private set; }

    public string Type { get; private set; } = default!;

    public string Content { get; private set; } = default!;

    public DateTime OccurredOnUtc { get; private set; }

    public DateTime? ProcessedOnUtc { get; private set; }

    public string? Error { get; private set; }
    public string CorrelationId { get; init; } = default!;

    private OutboxMessage() { }

    public OutboxMessage(
        Guid id,
        string type,
        string content,
        DateTime occurredOnUtc,
        string correlationId)
    {
        Id = id;
        Type = type;
        Content = content;
        OccurredOnUtc = occurredOnUtc;
        CorrelationId = correlationId;
    }

    public void MarkAsProcessed()
    {
        ProcessedOnUtc = DateTime.UtcNow;
    }

    public void MarkAsFailed(string error)
    {
        Error = error;
    }
}
