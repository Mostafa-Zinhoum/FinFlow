using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Transactions.Application.Commands.CompleteTransaction;
using Transactions.Application.Events;

namespace Transactions.Infrastructure.Messaging.Consumers;
    public sealed class PaymentConfirmedConsumer : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentConfirmedConsumer> _logger;
        private IConnection? _connection;
        private IModel? _channel;

    private readonly string _exchangeName = "finflow.exchange"; 
    private readonly string _queueName = "transactions.payment.confirmed";
    private readonly string _routingKey = "PaymentConfirmedIntegrationEvent";

    public PaymentConfirmedConsumer(
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration,
            ILogger<PaymentConfirmedConsumer> logger)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _configuration["RabbitMQ:Host"],
                    UserName = _configuration["RabbitMQ:Username"],
                    Password = _configuration["RabbitMQ:Password"],
                    VirtualHost = "/"
                };

                _logger.LogInformation("Connecting to RabbitMQ at {Host}...", factory.HostName);

                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                _logger.LogInformation("Declaring exchange {Exchange}", _exchangeName);
                _channel.ExchangeDeclare(
                    exchange: _exchangeName,
                    type: ExchangeType.Topic,
                    durable: true);

                _logger.LogInformation("Declaring queue {Queue}", _queueName);
                _channel.QueueDeclare(
                    queue: _queueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false);

                _logger.LogInformation("Binding queue {Queue} to exchange {Exchange} with routing key {RoutingKey}", 
                    _queueName, _exchangeName, _routingKey);
                _channel.QueueBind(
                    queue: _queueName,
                    exchange: _exchangeName,
                    routingKey: _routingKey);

                var consumer = new EventingBasicConsumer(_channel);

                consumer.Received += async (sender, args) =>
                {
                    try
                    {
                        var body = args.Body.ToArray();
                        var message = Encoding.UTF8.GetString(body);

                        var integrationEvent =
                            JsonSerializer.Deserialize<PaymentConfirmedIntegrationEvent>(message);

                        if (integrationEvent is null)
                            return;

                        using var scope = _scopeFactory.CreateScope();

                        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                        await mediator.Send(
                            new CompleteTransactionCommand(integrationEvent.TransactionId),
                            stoppingToken);

                        _channel.BasicAck(args.DeliveryTag, false);
                        _logger.LogInformation("Processed payment confirmed event for transaction {TransactionId}", 
                            integrationEvent.TransactionId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing message");
                    }
                };

                _logger.LogInformation("Starting to consume messages from queue {Queue}", _queueName);
                _channel.BasicConsume(
                    queue: _queueName,
                    autoAck: false,
                    consumer: consumer);


                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in PaymentConfirmedConsumer");
                throw;
            }
        }

        public override void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
            base.Dispose();
        }
    }

