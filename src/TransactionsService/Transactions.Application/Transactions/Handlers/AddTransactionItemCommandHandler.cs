
using FinFlow.BuildingBlocks.Results;
using MediatR;
using Transactions.Application.Abstractions;
using Transactions.Domain;

namespace Transactions.Application.Commands.AddTransactionItem;

public sealed class AddTransactionItemCommandHandler
    : IRequestHandler<AddTransactionItemCommand, Result>
{
    private readonly ITransactionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public AddTransactionItemCommandHandler(
        ITransactionRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        AddTransactionItemCommand request,
        CancellationToken cancellationToken)
    {
        var transaction = await _repository
            .GetByIdAsync(request.TransactionId, cancellationToken);

        if (transaction is null)
            return Result.Failure(TransactionErrors.NotFound);

        var result = transaction.AddItem(
            request.Name,
            request.UnitPrice,
            request.Quantity);

        if (result.IsFailure)
            return result;

        _repository.Update(transaction);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
