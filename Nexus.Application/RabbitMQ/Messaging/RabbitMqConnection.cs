using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.RabbitMQ.Messaging
{
    public class RabbitMqConnection
    {
        public async Task<IConnection> CreateConnection()
        {
            var factory = new ConnectionFactory()
            {
                HostName = "rabbitmq",
                UserName = "admin",
                Password = "admin"
            };


            return await factory.CreateConnectionAsync();
        }
    }
}
