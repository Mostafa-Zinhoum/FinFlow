using FinFlow.BuildingBlocks.Messaging;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Transactions.Application.Commands;
using Transactions.Application.Commands.AddTransactionItem;
using Transactions.Application.Commands.CancelTransaction;
using Transactions.Application.Commands.SubmitTransaction;

namespace Transactions.API.Controllers
{
    [ApiController]
    [Route("transactions")]
    public sealed class TransactionsController : ControllerBase
    {
        private readonly ISender _sender;

        public TransactionsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new CreateTransactionCommand(),
                cancellationToken);

            if (result.IsFailure)
                return BadRequest(result.Error);

            return Ok(result.Value);
        }

        [HttpPost("{id:guid}/items")]
        public async Task<IActionResult> AddItem(
            Guid id,
            AddTransactionItemRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new AddTransactionItemCommand(
                    id,
                    request.Name,
                    request.Quantity,
                    request.UnitPrice),
                cancellationToken);

            if (result.IsFailure)
                return BadRequest(result.Error);

            return Ok();
        }

        [HttpPost("{id:guid}/submit")]
        public async Task<IActionResult> Submit(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new SubmitTransactionCommand(id),
                cancellationToken);

            if (result.IsFailure)
                return BadRequest(result.Error);

            return Ok();
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new CancelTransactionCommand(id),
                cancellationToken);

            if (result.IsFailure)
                return BadRequest(result.Error);

            return Ok();
        }
        
    }

}
