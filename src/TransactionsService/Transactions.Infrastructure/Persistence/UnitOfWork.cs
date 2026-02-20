using FinFlow.BuildingBlocks.Domain;
using System.Text.Json;
using Transactions.Application.Abstractions;

namespace Transactions.Infrastructure.Persistence;

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly TransactionsDbContext _context;

    public UnitOfWork(TransactionsDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        //await ConvertDomainEventsToOutboxMessages();

        return await _context.SaveChangesAsync(cancellationToken);
    }

    /*
    private async Task ConvertDomainEventsToOutboxMessages()
    {
        var domainEvents = _context
            .ChangeTracker
            .Entries<AggregateRoot>()
            .Select(x => x.Entity)
            .SelectMany(x =>
            {
                var events = x.DomainEvents;
                x.ClearDomainEvents();
                return events;
            })
            .ToList();

        var outboxMessages = domainEvents
            .Select(domainEvent =>
            {
                var type = domainEvent.GetType().FullName!;
                var content = JsonSerializer.Serialize(
                    domainEvent,
                    domainEvent.GetType());

                return new OutboxMessage(
                    Guid.NewGuid(),
                    type,
                    content,
                    domainEvent.OccurredOnUtc);
            })
            .ToList();

        await _context.Set<OutboxMessage>().AddRangeAsync(outboxMessages);
    }
    */
}

