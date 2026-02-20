
using FinFlow.BuildingBlocks.Results;
using MediatR;

namespace Transactions.Application.Commands.AddTransactionItem;

public sealed record AddTransactionItemCommand(
    Guid TransactionId,
    string Name,
    int Quantity,
    decimal UnitPrice
) : IRequest<Result>;
