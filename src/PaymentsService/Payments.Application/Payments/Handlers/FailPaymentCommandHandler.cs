using FinFlow.BuildingBlocks.Domain;
using FinFlow.BuildingBlocks.Results;
using FinFlow.Payments.Application.Abstractions;
using FinFlow.Payments.Application.Payments.Commands;
using FinFlow.Payments.Domain.Errors;
using MediatR;

namespace FinFlow.Payments.Application.Payments.Handers;

public sealed class FailPaymentCommandHandler
    : IRequestHandler<FailPaymentCommand, Result>
{
    private readonly IPaymentRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public FailPaymentCommandHandler(
        IPaymentRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        FailPaymentCommand request,
        CancellationToken cancellationToken)
    {
        var payment = await _repository.GetByIdAsync(
            request.PaymentId,
            cancellationToken);

        if (payment is null)
            return Result.Failure(PaymentErrors.InvalidTransaction);

        var result = payment.Fail(request.Reason, request.CorrelationId);

        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
