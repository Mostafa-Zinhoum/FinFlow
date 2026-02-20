using FinFlow.BuildingBlocks.Results;
using MediatR;
using Transactions.Application.Abstractions;
using Transactions.Application.Commands;
using Transactions.Domain.Transactions;

namespace Transactions.Application.Handlers;

public sealed class CreateTransactionCommandHandler
    : IRequestHandler<CreateTransactionCommand, Result<Guid>>
{
    private readonly ITransactionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTransactionCommandHandler(
        ITransactionRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreateTransactionCommand request,
        CancellationToken cancellationToken)
    {
        var transaction = Transaction.Create();

        _repository.Add(transaction.Value);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(transaction.Value.Id);
    }
}
