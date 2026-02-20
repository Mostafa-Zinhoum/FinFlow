using Azure.Core;
using FinFlow.BuildingBlocks.Domain;
using FinFlow.BuildingBlocks.Results;
using MediatR;

namespace FinFlow.Payments.Application.Payments.Commands;

public sealed record FailPaymentCommand : IRequest<Result>
{
    public Guid PaymentId { get; }
    public string Reason { get; }
    public string CorrelationId { get; }

    public FailPaymentCommand(
        Guid paymentId,
        string reason,
        string? correlationId = null)
    {
        PaymentId = paymentId;
        Reason = reason;
        CorrelationId = correlationId ?? Guid.NewGuid().ToString();
    }
}
