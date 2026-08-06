using NexusApi.Application.RabbitMQ.Events;
using NexusApi.Application.RabbitMQ.Services.Interfaces;
using NexusApi.Infra.Data;
using System.Text.Json;

namespace NexusApi.Application.RabbitMQ.Services
{
    public class TaskHandler : ITaskHandler
    {
        private readonly AppDbContext _db;

        public TaskHandler(AppDbContext db)
        {
            _db = db;
        }

        public async Task HandleAsync(string message)
        {
            Console.WriteLine("Entrou no TaskHandler");
            var evento = JsonSerializer.Deserialize<TaskCreatedEvent>(message);

            if (evento is null)
                throw new Exception("Evento inválido.");

            var log = new Domain.Entities.TaskLog
            {
                Operation = "creation",
                Description = $"Task '{evento.Title}' criada.",
                Status = Domain.Entities.eLogStatus.Success,
                UserId = "4e9aebd0-c29a-4e4a-8c3b-a26ffe906cfd"
            };

            _db.TaskLogs.Add(log);

            await _db.SaveChangesAsync();
        }
    }
}
