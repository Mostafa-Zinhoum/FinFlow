using FinFlow.BuildingBlocks.Domain;
using FinFlow.BuildingBlocks.Infrastructure.Outbox;
using FinFlow.Payments.Application.IntegrationEvents;
using FinFlow.Payments.Domain.Events;
using Payments.Domain.Payments;
using System.Reflection.Metadata;
using System.Text.Json;

namespace FinFlow.Payments.Infrastructure.Outbox;

public sealed class PaymentOutboxMessageFactory : IOutboxMessageFactory
{
    public OutboxMessage? Create(IDomainEvent domainEvent)
    {
        object? integrationEvent = domainEvent switch
        {
            PaymentConfirmedDomainEvent confirmed =>
                new PaymentConfirmedIntegrationEvent(                
                    PaymentId : confirmed.PaymentId,
                    TransactionId : confirmed.TransactionId
                ),

            PaymentFailedDomainEvent failed =>
                new PaymentFailedIntegrationEvent(
                    PaymentId : failed.PaymentId,
                    TransactionId : failed.TransactionId,
                    Reason: failed.Reason,
                    OccurredOnUtc: DateTime.UtcNow)
                    ,

            _ => null
        };

        if (integrationEvent is null)
            return null;

        return new OutboxMessage(
            id : Guid.NewGuid(),
            occurredOnUtc: DateTime.UtcNow,
            type: integrationEvent.GetType().Name,
            content: JsonSerializer.Serialize(integrationEvent),
            correlationId: domainEvent.CorrelationId);
    }
}
