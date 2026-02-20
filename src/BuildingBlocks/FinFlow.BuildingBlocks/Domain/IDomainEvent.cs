using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinFlow.BuildingBlocks.Domain
{
    public interface IDomainEvent
    {
        Guid Id { get; }
        DateTime OccurredOnUtc { get; }
        string CorrelationId { get; }
    }
}
