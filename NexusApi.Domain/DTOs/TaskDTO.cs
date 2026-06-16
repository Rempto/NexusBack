using NexusApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Domain.DTOs
{
    public class TaskDTO
    {
        public TaskDTO() { }
        public TaskDTO(Entities.Task task)
        {
            Id = task.Id;
            Title = task.Title;
            Description = task.Description;
            Status = task.Status;
            Priority = task.Priority;
            DueDate = task.DueDate;
            IsAiGenerated = task.IsAiGenerated;
            UserId = task.UserId;
            ProjectId = task.ProjectId;
            CreatedAt = task.CreatedAt;
            UpdatedAt = task.UpdatedAt;
            Order = task.Order;

            User = task.User != null ? new UserDTO(task.User) : null;
            Project = task.Project != null ? new ProjectDTO(task.Project) : null;
            Tags = task.Tags != null ? task.Tags.Select(x => new TaskTagDTO(x)).ToList() : null;
        }
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public eTaskStatus Status { get; set; }
        public eTaskPriority Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsAiGenerated { get; set; }
        public string? UserId { get; set; }
        public UserDTO? User { get; set; }
        public Guid ProjectId { get; set; }
        public ProjectDTO? Project { get; set; }
        public List<TaskTagDTO>? Tags { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int Order { get; set; }
    }

    public class TaskManageDTO
    {

        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public eTaskStatus Status { get; set; } = eTaskStatus.ToDo;
        public eTaskPriority Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsAiGenerated { get; set; } = false;
        public string? UserId { get; set; }
        public Guid ProjectId { get; set; }
        public List<TaskTagManageDTO>? Tags { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int Order { get; set; }

        public Entities.Task BuildToEntity()
        {
            return new Entities.Task()
            {
                Id = this.Id != null? (Guid)this.Id : new Guid(),
                Title = this.Title,
                Description = this.Description,
                Status = this.Status,
                Priority = this.Priority,
                DueDate = this.DueDate,
                IsAiGenerated = this.IsAiGenerated,
                UserId = this.UserId,
                ProjectId = this.ProjectId,
                CreatedAt = this.CreatedAt,
                UpdatedAt = this.UpdatedAt,
                Order = this.Order,

                Tags = this.Tags != null ? this.Tags.Select(x => x.BuildToEntity()).ToList() : null
            };
        }
    }
}
