using FinFlow.BuildingBlocks.Domain;
using FinFlow.BuildingBlocks.Infrastructure.Outbox;
using FinFlow.BuildingBlocks.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Transactions.Application.Events;
using Transactions.Domain.Transactions.Events;

namespace Transactions.Infrastructure.Outbox;
public sealed class TransactionOutboxMessageFactory : IOutboxMessageFactory
{
    public OutboxMessage? Create(IDomainEvent domainEvent)
    {
        object? integrationEvent = domainEvent switch
        {
            TransactionSubmittedDomainEvent submitted=>
                new TransactionSubmittedIntegrationEvent(
                    TransactionId: submitted.TransactionId,
                    TotalAmount: submitted.TotalAmount
                ),

            _ => null
        };

        if (integrationEvent is null)
            return null;

        return new OutboxMessage(
            id: Guid.NewGuid(),
            occurredOnUtc: DateTime.UtcNow,
            type: integrationEvent.GetType().Name,
            content: JsonSerializer.Serialize(integrationEvent),
            correlationId: domainEvent.CorrelationId);
    }
}
