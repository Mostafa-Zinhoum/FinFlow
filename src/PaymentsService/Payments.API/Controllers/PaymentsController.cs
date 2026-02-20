
using FinFlow.Payments.Application.Payments.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FinFlow.Payments.API.Controllers;

[ApiController]
[Route("payments")]
public sealed class PaymentsController : ControllerBase
{
    private readonly ISender _sender;

    public PaymentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("start")]
    public async Task<IActionResult> Start(
        [FromBody] StartPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new StartPaymentCommand(
                request.TransactionId,
                request.Amount),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ConfirmPaymentCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok();
    }

    [HttpPost("{id:guid}/fail")]
    public async Task<IActionResult> Fail(
        Guid id,
        [FromBody] FailPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new FailPaymentCommand(id, request.Reason),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok();
    }
}
