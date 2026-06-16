using NexusApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Models
{
    internal class TaskModels
    {
    }
    public class TaskFilterAndPaginatedModel : PaginatedObjectFilter
    {
        public string? Search { get; set; }
        public eTaskStatus? Status { get; set; } 
        public Guid? ProjectId { get; set; }
    }
    public class UpdateStatusModel
    {
        public Guid Id { get; set; }
        public eTaskStatus Status { get; set; }
    }
}
