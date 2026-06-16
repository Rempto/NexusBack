using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Domain.Entities
{
    public class Tag : Base
    {
        public string Name { get; set; }
        public string? Color { get; set; }
        public TagType Type { get; set; }

        public string UserId { get; set; }
        public User? User { get; set; }

        public List<TaskTag>? Tasks { get; set; }

    }

    public enum TagType
    {
        Task,
        User,
        Project
    }
}
