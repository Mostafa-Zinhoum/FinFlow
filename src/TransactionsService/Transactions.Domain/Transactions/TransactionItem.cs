using FinFlow.BuildingBlocks.Domain;
using FinFlow.BuildingBlocks.Results;

namespace Transactions.Domain.Transactions;

public sealed class TransactionItem : Entity
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = default!;

    public decimal UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public decimal LineTotal => UnitPrice * Quantity;

    private TransactionItem() { } // For EF

    private TransactionItem(Guid id, string name, decimal unitPrice, int quantity)
    {
        Id = id;
        Name = name;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    internal static Result<TransactionItem> Create(
        string name,
        decimal unitPrice,
        int quantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result<TransactionItem>.Failure(
                TransactionErrors.InvalidItemName);

        if (unitPrice <= 0)
            return Result<TransactionItem>.Failure(
                TransactionErrors.InvalidItemPrice);

        if (quantity <= 0)
            return Result<TransactionItem>.Failure(
                TransactionErrors.InvalidItemQuantity);

        var item = new TransactionItem(
            Guid.NewGuid(),
            name,
            unitPrice,
            quantity);

        return Result<TransactionItem>.Success(item);
    }

    internal Result UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            return Result.Failure(TransactionErrors.InvalidItemQuantity);

        Quantity = newQuantity;

        return Result.Success();
    }
}
