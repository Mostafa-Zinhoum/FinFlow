
using FinFlow.BuildingBlocks.Results;
using MediatR;

namespace Transactions.Application.Commands.CancelTransaction;

public sealed record CancelTransactionCommand(
    Guid TransactionId
) : IRequest<Result>;
