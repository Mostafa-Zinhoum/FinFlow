using FinFlow.BuildingBlocks.Results;
using MediatR;

namespace Transactions.Application.Commands;

public sealed record CreateTransactionCommand() : IRequest<Result<Guid>>;
