using FinFlow.BuildingBlocks.Domain;

namespace Transactions.Domain.Transactions.Events;

public sealed class TransactionCompletedDomainEvent : DomainEvent
{
    public Guid TransactionId { get; }

    public TransactionCompletedDomainEvent(Guid transactionId)
    {
        TransactionId = transactionId;
    }
}
