using FinFlow.BuildingBlocks.Results;

namespace Transactions.Domain
{
    public static class TransactionErrors
    {
        public static readonly Error NotFound = 
            Error.Create("Transaction.NotFound", "Transaction not found.");

        public static readonly Error NoItems =
            Error.Create("Transaction.NoItems", "Transaction must have at least one item.");

        public static readonly Error InvalidState =
            Error.Create("Transaction.InvalidState", "Transaction state does not allow this operation.");

        public static readonly Error InvalidItemName =
            Error.Create("Transaction.InvalidItemName", "Item name is required.");

        public static readonly Error InvalidItemPrice =
            Error.Create("Transaction.InvalidItemPrice", "Item price must be greater than zero.");

        public static readonly Error InvalidItemQuantity =
            Error.Create("Transaction.InvalidItemQuantity", "Item quantity must be greater than zero.");

        public static readonly Error ItemNotFound =
            Error.Create("Transaction.ItemNotFound", "Item not found in transaction.");

        public static readonly Error CannotCancelCompleted = 
            Error.Create("Transaction.CannotCancelCompleted", "Cannot cancel a completed transaction.");
    }
}
