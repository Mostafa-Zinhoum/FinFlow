using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using FinFlow.BuildingBlocks.Domain;

namespace FinFlow.BuildingBlocks.Infrastructure.Outbox;
    public sealed class ConvertDomainEventsToOutboxMessagesInterceptor
    : SaveChangesInterceptor
    {
        private readonly IOutboxMessageFactory _factory;

        public ConvertDomainEventsToOutboxMessagesInterceptor(
            IOutboxMessageFactory factory)
        {
            _factory = factory;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var dbContext = eventData.Context;

            if (dbContext is null)
                return base.SavingChangesAsync(eventData, result, cancellationToken);

        // 1. Extract the events first (Read-only)
        var domainEvents = dbContext.ChangeTracker
            .Entries<AggregateRoot>()
            .SelectMany(x => x.Entity.DomainEvents)
            .ToList();

        foreach (var domainEvent in domainEvents)
            {
                var outboxMessage = _factory.Create(domainEvent);

                if (outboxMessage is not null)
                {
                    dbContext.Set<OutboxMessage>().Add(outboxMessage);
                }
            }

        // 2. Clear the events from the entities (Action)
        dbContext.ChangeTracker
            .Entries<AggregateRoot>()
            .ToList() // ToList ensures we don't clear while the tracker is iterating
            .ForEach(x => x.Entity.ClearDomainEvents());

        return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }


