using FinFlow.BuildingBlocks.Domain;

namespace FinFlow.Payments.Domain.Events;

public sealed class PaymentFailedDomainEvent : DomainEvent
{
    public Guid PaymentId { get; }
    public Guid TransactionId { get; }
    public string Reason { get; }

    public PaymentFailedDomainEvent(
        Guid paymentId,
        Guid transactionId,
        string reason,
        string correlationId) : base(correlationId)
    {
        PaymentId = paymentId;
        TransactionId = transactionId;
        Reason = reason;
    }
}
