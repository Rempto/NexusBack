using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Domain.DTOs
{
    internal class TaskSuggestion
    {
    }
    public class TaskSuggestionDTO
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public List<string> Tags { get; set; } = [];
    }
}
