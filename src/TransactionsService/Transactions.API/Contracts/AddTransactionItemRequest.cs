public sealed record AddTransactionItemRequest(
    string Name,
    int Quantity,
    decimal UnitPrice);