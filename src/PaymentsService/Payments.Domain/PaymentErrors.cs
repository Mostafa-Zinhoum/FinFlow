
using FinFlow.BuildingBlocks.Results;

namespace FinFlow.Payments.Domain.Errors;

public static class PaymentErrors
{
    public static readonly Error InvalidTransaction =
         Error.Create("Payment.InvalidTransaction",
            "Transaction id is invalid.");

    public static readonly Error InvalidAmount =
         Error.Create("Payment.InvalidAmount",
            "Payment amount must be greater than zero.");

    public static readonly Error InvalidState =
         Error.Create("Payment.InvalidState",
            "The payment is not in a valid state for this operation.");

    public static readonly Error AlreadyProcessed =
         Error.Create("Payment.AlreadyProcessed",
            "The payment has already been processed.");

    public static readonly Error EmptyFailureReason =
         Error.Create("Payment.EmptyFailureReason",
            "Failure reason must be provided.");
}
