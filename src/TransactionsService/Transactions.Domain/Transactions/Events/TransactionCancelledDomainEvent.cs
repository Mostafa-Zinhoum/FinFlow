using FinFlow.BuildingBlocks.Domain;

namespace Transactions.Domain.Transactions.Events;

public sealed class TransactionCancelledDomainEvent : DomainEvent
{
    public Guid TransactionId { get; }

    public TransactionCancelledDomainEvent(Guid transactionId)
    {
        TransactionId = transactionId;
    }
}
