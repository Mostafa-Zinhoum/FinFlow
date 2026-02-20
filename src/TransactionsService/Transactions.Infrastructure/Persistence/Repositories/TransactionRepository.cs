using Microsoft.EntityFrameworkCore;
using Transactions.Application.Abstractions;
using Transactions.Domain.Transactions;

namespace Transactions.Infrastructure.Persistence.Repositories;

internal sealed class TransactionRepository
    : ITransactionRepository
{
    private readonly TransactionsDbContext _context;

    public TransactionRepository(TransactionsDbContext context)
    {
        _context = context;
    }

    public async Task<Transaction?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Transactions
            .Where(t => t.Id == id)
            .Include(t => t.Items)
            .FirstOrDefaultAsync(cancellationToken);

    }

    public void Add(Transaction transaction)
    {
        _context.Transactions.Add(transaction);
    }

    public void Update(Transaction transaction)
    {
        _context.Transactions.Update(transaction);
    }
}
