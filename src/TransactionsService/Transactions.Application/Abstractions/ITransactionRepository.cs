namespace Transactions.Application.Abstractions;

using global::Transactions.Domain.Transactions;
public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    void Add(Transaction transaction);

    void Update(Transaction transaction);
}
