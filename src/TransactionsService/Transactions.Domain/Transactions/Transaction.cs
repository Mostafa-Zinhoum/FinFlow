using FinFlow.BuildingBlocks.Domain;
using FinFlow.BuildingBlocks.Results;
using Transactions.Domain.Transactions.Events;

namespace Transactions.Domain.Transactions;

public sealed class Transaction : AggregateRoot
{
    private readonly List<TransactionItem> _items = new();

    public Guid Id { get; private set; }

    public TransactionStatus Status { get; private set; }

    public decimal TotalAmount { get; private set; }

    public IReadOnlyCollection<TransactionItem> Items => _items.AsReadOnly();

    public DateTime CreatedOnUtc { get; private set; }

    public DateTime? SubmittedOnUtc { get; private set; }

    public DateTime? CompletedOnUtc { get; private set; }

    private Transaction() { } // For EF

    private Transaction(Guid id)
    {
        Id = id;
        Status = TransactionStatus.Draft;
        CreatedOnUtc = DateTime.UtcNow;
        TotalAmount = 0;
    }

    public static Result<Transaction> Create()
    {
        var transaction = new Transaction(Guid.NewGuid());
        return Result<Transaction>.Success(transaction);
    }

    #region Behaviors

    private void RecalculateTotal()
    {
        TotalAmount = _items.Sum(i => i.LineTotal);
    }

    public Result MarkAsCompleted()
    {
        if (Status != TransactionStatus.Submitted)
            return Result.Failure(TransactionErrors.InvalidState);

        Status = TransactionStatus.Completed;
        CompletedOnUtc = DateTime.UtcNow;

        AddDomainEvent(new TransactionCompletedDomainEvent(Id));

        return Result.Success();
    }

    public Result Cancel()
    {
        if (Status == TransactionStatus.Completed)
            return Result.Failure(TransactionErrors.CannotCancelCompleted);

        if (Status == TransactionStatus.Cancelled)
            return Result.Failure(TransactionErrors.InvalidState);

        Status = TransactionStatus.Cancelled;

        AddDomainEvent(new TransactionCancelledDomainEvent(Id));

        return Result.Success();
    }
    
    public Result Submit()
    {
        if (Status != TransactionStatus.Draft)
            return Result.Failure(TransactionErrors.InvalidState);

        if (!_items.Any())
            return Result.Failure(TransactionErrors.NoItems);

        Status = TransactionStatus.Submitted;
        SubmittedOnUtc = DateTime.UtcNow;

        AddDomainEvent(new TransactionSubmittedDomainEvent(Id,TotalAmount));

        return Result.Success();
    }

    public Result RemoveItem(Guid itemId)
    {
        if (Status != TransactionStatus.Draft)
            return Result.Failure(TransactionErrors.InvalidState);

        var item = _items.FirstOrDefault(x => x.Id == itemId);

        if (item is null)
            return Result.Failure(TransactionErrors.ItemNotFound);

        _items.Remove(item);

        RecalculateTotal();

        return Result.Success();
    }

    public Result UpdateItemQuantity(Guid itemId, int newQuantity)
    {
        if (Status != TransactionStatus.Draft)
            return Result.Failure(TransactionErrors.InvalidState);

        var item = _items.FirstOrDefault(x => x.Id == itemId);

        if (item is null)
            return Result.Failure(TransactionErrors.ItemNotFound);

        var result = item.UpdateQuantity(newQuantity);

        if (result.IsFailure)
            return result;

        RecalculateTotal();

        return Result.Success();
    }

    public Result AddItem(string name, decimal unitPrice, int quantity)
    {
        if (Status != TransactionStatus.Draft)
            return Result.Failure(TransactionErrors.InvalidState);

        var itemResult = TransactionItem.Create(name, unitPrice, quantity);

        if (itemResult.IsFailure)
            return Result.Failure(itemResult.Error);

        _items.Add(itemResult.Value);

        RecalculateTotal();

        return Result.Success();
    }



    #endregion
}
