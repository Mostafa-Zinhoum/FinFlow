using System.Text.Json;

namespace FinFlow.BuildingBlocks.Infrastructure.Outbox;

public sealed class JsonOutboxSerializer : IOutboxSerializer
{
    private static readonly JsonSerializerOptions _options =
        new(JsonSerializerDefaults.Web);

    public string Serialize(object domainEvent)
        => JsonSerializer.Serialize(domainEvent, _options);
}
