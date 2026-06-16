using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Domain.Entities
{
    public class Project : Base
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }  // hex para identificação visual
        public eProjectStatus Status { get; set; }   
        public DateTime? DueDate { get; set; }

        public string UserId { get; set; }
        public User? User { get; set; }

        public List<Task>? Tasks { get; set; }

    }

    public enum eProjectStatus
    {
        Active,
        Paused,
        Completed,
        Archived
    }
}
