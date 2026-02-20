using FinFlow.BuildingBlocks.Domain;
using FinFlow.BuildingBlocks.Results;
using MediatR;

namespace FinFlow.Payments.Application.Payments.Commands;

public sealed record ConfirmPaymentCommand : IRequest<Result>
{
    public Guid PaymentId { get; }
    public string CorrelationId { get; }

    public ConfirmPaymentCommand(
        Guid paymentId,
        string? correlationId = null)
    {
        PaymentId = paymentId;
        CorrelationId = correlationId ?? Guid.NewGuid().ToString();
    }
}

