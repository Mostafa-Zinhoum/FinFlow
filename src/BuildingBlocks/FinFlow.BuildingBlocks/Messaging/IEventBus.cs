

namespace FinFlow.BuildingBlocks.Messaging
{

    public interface IEventBus
    {
        Task PublishAsync(
            string eventType,
            string content,
            string correlationId,
            CancellationToken cancellationToken = default);
    }


}
