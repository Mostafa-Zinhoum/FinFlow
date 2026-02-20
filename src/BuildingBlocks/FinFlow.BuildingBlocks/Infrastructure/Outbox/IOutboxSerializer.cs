namespace FinFlow.BuildingBlocks.Infrastructure.Outbox;

public interface IOutboxSerializer
{
    string Serialize(object domainEvent);
}
