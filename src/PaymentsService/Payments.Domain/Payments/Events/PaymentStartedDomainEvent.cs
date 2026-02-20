using FinFlow.BuildingBlocks.Domain;

namespace FinFlow.Payments.Domain.Events;

public sealed class PaymentStartedDomainEvent : DomainEvent
{    
    public Guid PaymentId { get; }
    public Guid TransactionId { get; }
    public decimal Amount { get; }

    public PaymentStartedDomainEvent(
        Guid paymentId,
        Guid transactionId,
        decimal amount,
        string correlationId) : base(correlationId)
    {
        PaymentId = paymentId;
        TransactionId = transactionId;
        Amount = amount;
    }
}
