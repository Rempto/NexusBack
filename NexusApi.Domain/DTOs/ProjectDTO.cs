using NexusApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Domain.DTOs
{
    public class ProjectDTO : Base
    {
        public ProjectDTO() { }
        public ProjectDTO(Project project)
        {
            Id = project.Id;
            Name = project.Name;
            Description = project.Description;
            Color = project.Color;
            Status = project.Status;
            DueDate = project.DueDate;
            UserId = project.UserId;
            User = project.User != null ? new UserDTO(project.User) : null;
            Tasks = project.Tasks != null ? project.Tasks.Select(t => new TaskDTO(t)).ToList() : null;
        }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }  // hex para identificação visual
        public eProjectStatus Status { get; set; }
        public DateTime? DueDate { get; set; }

        public string UserId { get; set; }
        public UserDTO? User { get; set; }

        public List<TaskDTO>? Tasks { get; set; }
    }

    public class ProjectManageDTO : Base
    {

        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }  // hex para identificação visual
        public eProjectStatus Status { get; set; }
        public DateTime? DueDate { get; set; }
        public string UserId { get; set; }

        public Project BuildToEntity()
        {
            return new Project
            {
                Id = this.Id != null ? (Guid)this.Id : new Guid(),
                Name = Name,
                Description = Description,
                Color = Color,
                Status = Status,
                DueDate = DueDate,
                UserId = UserId
            };
        }
    }

    public class ProjectReducedDTO : Base
    {
        public ProjectReducedDTO() { }
        public ProjectReducedDTO(Project project)
        {
            Id = project.Id;
            Name = project.Name;
            Description = project.Description;
            Color = project.Color;
            Status = project.Status;
            DueDate = project.DueDate;
            UserId = project.UserId;
            User = project.User != null ? new UserReducedDTO(project.User) : null;
        }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }  // hex para identificação visual
        public eProjectStatus Status { get; set; }
        public DateTime? DueDate { get; set; }

        public string UserId { get; set; }
        public UserReducedDTO? User { get; set; }
    }
}
