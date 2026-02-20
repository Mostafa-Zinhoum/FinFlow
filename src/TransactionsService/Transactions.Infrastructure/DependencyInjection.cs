using FinFlow.BuildingBlocks.Infrastructure.Outbox;
using FinFlow.BuildingBlocks.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Transactions.Application.Abstractions;
using Transactions.Infrastructure.Messaging.Consumers;
using Transactions.Infrastructure.Outbox;
using Transactions.Infrastructure.Persistence;
using Transactions.Infrastructure.Persistence.Repositories;

namespace Transactions.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTransactionInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {

        services.AddOutbox();

        services.AddDbContext<TransactionsDbContext>((sp, options) =>
        {
            var interceptor = sp.GetRequiredService<
                ConvertDomainEventsToOutboxMessagesInterceptor>();

            options.UseSqlServer(
                configuration.GetConnectionString("TransactionDb"),
                b => b.MigrationsAssembly("Transactions.Infrastructure"));

            options.AddInterceptors(interceptor);
        });


        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IEventBus, RabbitMqEventBus>();
        services.AddHostedService<OutboxProcessor<TransactionsDbContext>>();
        services.AddHostedService<PaymentConfirmedConsumer>();
        services.AddHostedService<PaymentFailedConsumer>();
        services.AddScoped<IOutboxMessageFactory, TransactionOutboxMessageFactory>();


        return services;
    }
}
