using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NexusApi.Application.RabbitMQ.Messaging
{
    public class EventPublisher
    {
        private readonly RabbitMqConnection _connection;

        public EventPublisher(RabbitMqConnection connection)
        {
            _connection = connection;
        }


        public async Task Publish<T>(T message)
        {
            await using var connection = await _connection.CreateConnection();

            await using var channel = await connection.CreateChannelAsync();


            await channel.QueueDeclareAsync(
                queue: "tasks",
                durable: true,
                exclusive: false,
                autoDelete: false
            );


            var json = JsonSerializer.Serialize(message);

            var body = Encoding.UTF8.GetBytes(json);


            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: "tasks",
                mandatory: false,
                body: body
            );
        }
    }

}