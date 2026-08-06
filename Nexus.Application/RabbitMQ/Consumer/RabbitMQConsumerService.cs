using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NexusApi.Application.RabbitMQ.Messaging;
using NexusApi.Application.RabbitMQ.Services.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace NexusApi.Application.RabbitMQ.Consumer
{
    public class RabbitMQConsumerService : BackgroundService
    {
        private readonly RabbitMqConnection _connection;
        private readonly ILogger<RabbitMQConsumerService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public RabbitMQConsumerService(
            RabbitMqConnection connection,
            ILogger<RabbitMQConsumerService> logger,
            IServiceScopeFactory scopeFactory)
        {
            _connection = connection;
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Iniciando RabbitMQ Consumer...");

            var connection = await _connection.CreateConnection();
            var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: "tasks",
                durable: true,
                exclusive: false,
                autoDelete: false);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (sender, ea) =>
            {
                Console.WriteLine("Mensagem recebida!");
                try
                {
                    var message = Encoding.UTF8.GetString(ea.Body.ToArray());

                    Console.WriteLine(message);

                    _logger.LogInformation("Mensagem recebida: {Message}", message);

                    using var scope = _scopeFactory.CreateScope();

                    var handler = scope.ServiceProvider.GetRequiredService<ITaskHandler>();

                    await handler.HandleAsync(message);

                    await channel.BasicAckAsync(ea.DeliveryTag, false);

                    _logger.LogInformation("Mensagem processada.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao processar mensagem.");

                    await channel.BasicNackAsync(
                        ea.DeliveryTag,
                        false,
                        true);
                }
            };
            Console.WriteLine("Consumer iniciado");
            var consumerTag = await channel.BasicConsumeAsync(
    queue: "tasks",
    autoAck: false,
    consumer: consumer);

            Console.WriteLine($"ConsumerTag = {consumerTag}");
            await Task.Delay(Timeout.Infinite, stoppingToken);

        }
    }
}