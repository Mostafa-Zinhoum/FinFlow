
using FinFlow.BuildingBlocks.Results;
using MediatR;

namespace Transactions.Application.Commands.SubmitTransaction;

public sealed record SubmitTransactionCommand(
    Guid TransactionId
) : IRequest<Result>;
