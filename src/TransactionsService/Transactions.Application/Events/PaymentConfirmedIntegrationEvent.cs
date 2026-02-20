using FinFlow.BuildingBlocks.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Transactions.Application.Events
{
    public sealed record PaymentConfirmedIntegrationEvent(Guid TransactionId) : IntegrationEvent;
    public sealed record PaymentFailedIntegrationEvent(Guid TransactionId) : IntegrationEvent;
}
