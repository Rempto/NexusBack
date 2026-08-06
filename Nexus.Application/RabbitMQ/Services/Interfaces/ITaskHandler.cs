using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.RabbitMQ.Services.Interfaces
{
    public interface ITaskHandler
    {
        Task HandleAsync(string message);
    }
}
