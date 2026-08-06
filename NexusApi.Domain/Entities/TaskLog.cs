using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Domain.Entities
{
    public class TaskLog : Base
    {
        public string Operation { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public eLogStatus Status { get; set; }
        public User? User { get; set; }
        public string UserId { get; set; }
    }

    public enum eLogStatus
    {
        Success,
        Erro
    }
}
