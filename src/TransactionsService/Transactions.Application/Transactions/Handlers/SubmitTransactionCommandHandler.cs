
using FinFlow.BuildingBlocks.Results;
using MediatR;
using Transactions.Application.Abstractions;
using Transactions.Domain;

namespace Transactions.Application.Commands.SubmitTransaction;

public sealed class SubmitTransactionCommandHandler
    : IRequestHandler<SubmitTransactionCommand, Result>
{
    private readonly ITransactionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitTransactionCommandHandler(
        ITransactionRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        SubmitTransactionCommand request,
        CancellationToken cancellationToken)
    {
        var transaction = await _repository
            .GetByIdAsync(request.TransactionId, cancellationToken);

        if (transaction is null)
            return Result.Failure(TransactionErrors.NotFound);

        var result = transaction.Submit();

        if (result.IsFailure)
            return result;

        _repository.Update(transaction);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
