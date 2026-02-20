using FinFlow.BuildingBlocks.Infrastructure.Outbox;
using FinFlow.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Payments.Domain.Payments;
using System.Reflection.Emit;

namespace FinFlow.Payments.Infrastructure.Persistence;

public sealed class PaymentsDbContext : DbContext
{
    public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PaymentsDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
