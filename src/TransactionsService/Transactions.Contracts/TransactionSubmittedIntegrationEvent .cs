using FinFlow.BuildingBlocks.Messaging;

public sealed record TransactionSubmittedIntegrationEvent(Guid TransactionId, decimal TotalAmount) : IntegrationEvent;
