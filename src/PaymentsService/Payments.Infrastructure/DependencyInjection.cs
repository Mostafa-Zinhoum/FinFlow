using FinFlow.BuildingBlocks.Infrastructure.Outbox;
using FinFlow.BuildingBlocks.Messaging;
using FinFlow.Payments.Application.Abstractions;
using FinFlow.Payments.Infrastructure.Outbox;
using FinFlow.Payments.Infrastructure.Persistence;
using FinFlow.Payments.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinFlow.Payments.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPaymentsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {

        services.AddOutbox();

        services.AddDbContext<PaymentsDbContext>((sp, options) =>
        {
            var interceptor = sp.GetRequiredService<
                ConvertDomainEventsToOutboxMessagesInterceptor>();

            options.UseSqlServer(
                configuration.GetConnectionString("PaymentsDb"));

            options.AddInterceptors(interceptor);
        });

        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IEventBus, RabbitMqEventBus>();
        services.AddHostedService<OutboxProcessor<PaymentsDbContext>>();

        services.AddHostedService<TransactionSubmittedConsumer>();

        services.AddScoped<IOutboxMessageFactory, PaymentOutboxMessageFactory>();

        return services;
    }
}
