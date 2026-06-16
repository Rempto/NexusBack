using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Domain.Entities
{
    public class Task : Base
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public eTaskStatus Status { get; set; }      
        public eTaskPriority Priority { get; set; }  
        public DateTime? DueDate { get; set; }
        public bool IsAiGenerated { get; set; }
        public int Order { get; set; } = 0;

        public string? UserId { get; set; }
        public User? User { get; set; }

        public Guid ProjectId { get; set; }
        public Project? Project { get; set; }

        public List<TaskTag>? Tags { get; set; }
    }

    public enum eTaskStatus
    {
        ToDo,
        InProgress,
        Done,
        Archived
    }

    public enum eTaskPriority
    {
        Low,
        Medium,
        High,
        Urgent
    }
}
