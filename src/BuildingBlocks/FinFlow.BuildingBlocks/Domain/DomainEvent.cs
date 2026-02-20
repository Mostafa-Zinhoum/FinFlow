using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinFlow.BuildingBlocks.Domain;

public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent(string? correlationId = null)
    {
        Id = Guid.NewGuid();
        OccurredOnUtc = DateTime.UtcNow;
        CorrelationId = correlationId ?? Guid.NewGuid().ToString();
    }

    public Guid Id { get; }
    public DateTime OccurredOnUtc { get; }
    public string CorrelationId
    {
        get;
    }
}
