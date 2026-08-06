using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.RabbitMQ.Events
{
    internal class TaskMovedEvent
    {
        public Guid TaskId { get; set; }

        public string Title { get; set; } = "";
        public string UserId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
