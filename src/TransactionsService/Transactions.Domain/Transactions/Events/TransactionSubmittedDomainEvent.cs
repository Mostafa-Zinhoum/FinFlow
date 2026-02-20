using FinFlow.BuildingBlocks.Domain;

namespace Transactions.Domain.Transactions.Events;

public sealed class TransactionSubmittedDomainEvent : DomainEvent
{
    public Guid TransactionId { get; }
    public decimal TotalAmount { get; }


    public TransactionSubmittedDomainEvent(Guid transactionId, decimal totalAmount)
    {
        TransactionId = transactionId;
        TotalAmount = totalAmount;
    }
}
