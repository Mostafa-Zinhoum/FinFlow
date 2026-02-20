
using FinFlow.BuildingBlocks.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Transactions.Domain.Transactions;

namespace Transactions.Infrastructure.Persistence;

public sealed class TransactionsDbContext : DbContext
{
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public TransactionsDbContext(
        DbContextOptions<TransactionsDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(TransactionsDbContext).Assembly);
    }
}
