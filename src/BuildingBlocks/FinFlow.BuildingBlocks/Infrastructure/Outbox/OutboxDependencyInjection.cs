using Microsoft.Extensions.DependencyInjection;

namespace FinFlow.BuildingBlocks.Infrastructure.Outbox;

public static class OutboxDependencyInjection
{
    public static IServiceCollection AddOutbox(
        this IServiceCollection services)
    {
        services.AddSingleton<IOutboxSerializer, JsonOutboxSerializer>();

        services.AddScoped<ConvertDomainEventsToOutboxMessagesInterceptor>();

        return services;
    }
}
