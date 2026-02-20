using FinFlow.BuildingBlocks.Messaging;

namespace FinFlow.Payments.Application.IntegrationEvents;

public sealed record PaymentConfirmedIntegrationEvent(Guid PaymentId, Guid TransactionId) : IntegrationEvent;

public sealed record PaymentFailedIntegrationEvent(Guid PaymentId, Guid TransactionId, string Reason, DateTime OccurredOnUtc) : IntegrationEvent;

public sealed record TransactionSubmittedIntegrationEvent(Guid TransactionId, decimal TotalAmount) : IntegrationEvent;