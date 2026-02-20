
using FinFlow.BuildingBlocks.Results;
using MediatR;

namespace Transactions.Application.Commands.CompleteTransaction;

public sealed record CompleteTransactionCommand(
    Guid TransactionId
) : IRequest<Result>;
