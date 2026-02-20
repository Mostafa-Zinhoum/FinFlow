using FinFlow.BuildingBlocks.Domain;
using FinFlow.BuildingBlocks.Results;
using FinFlow.Payments.Application.Abstractions;
using FinFlow.Payments.Application.Payments.Commands;
using FinFlow.Payments.Domain;
using FinFlow.Payments.Domain.Errors;
using MediatR;
using Payments.Domain.Payments;

namespace FinFlow.Payments.Application.Payments.Handlers;

public sealed class StartPaymentCommandHandler
    : IRequestHandler<StartPaymentCommand, Result<Guid>>
{
    private readonly IPaymentRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public StartPaymentCommandHandler(
        IPaymentRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        StartPaymentCommand request,
        CancellationToken cancellationToken)
    {

        // 🔹 Idempotency Check
        var existing = await _repository
            .GetByTransactionIdAsync(request.TransactionId, cancellationToken);

        if (existing is not null)
            return Result<Guid>.Success(existing.Id);


        var paymentResult = Payment.Start(
            request.TransactionId,
            request.Amount,
            request.CorrelationId);

        if (paymentResult.IsFailure)
            return Result<Guid>.Failure(paymentResult.Error);

        paymentResult.Value.Process(request.CorrelationId);

        var payment = paymentResult.Value;

        await _repository.AddAsync(payment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(payment.Id);
    }
}
