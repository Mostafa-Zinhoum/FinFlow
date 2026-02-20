using FinFlow.BuildingBlocks.Domain;
namespace FinFlow.BuildingBlocks.Infrastructure.Outbox;

public interface IOutboxMessageFactory
{
    OutboxMessage? Create(IDomainEvent domainEvent);
}
