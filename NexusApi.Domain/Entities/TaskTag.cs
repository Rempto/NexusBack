using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Domain.Entities
{
    public class TaskTag : Base
    {
        public Guid TaskId { get; set; }
        public Task? Task { get; set; }
        public Guid TagId { get; set; }
        public Tag? Tag { get; set; }
    }
}
