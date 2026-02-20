
using FinFlow.BuildingBlocks.Results;
using MediatR;

namespace FinFlow.Payments.Application.Payments.Commands;

public sealed record StartPaymentCommand: IRequest<Result<Guid>>
{
    public Guid TransactionId { get; }
    public decimal Amount { get; }
    public string CorrelationId { get; }

    public StartPaymentCommand(
        Guid transactionId,
        decimal amount,
        string? correlationId = null)
    {
        TransactionId = transactionId;
        Amount = amount;
        CorrelationId = correlationId ?? Guid.NewGuid().ToString();
    }
}
