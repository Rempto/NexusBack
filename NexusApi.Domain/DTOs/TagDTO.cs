using Microsoft.VisualBasic;
using NexusApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace NexusApi.Domain.DTOs
{
    public class TagDTO : Base
    {
        public TagDTO() { }
        public TagDTO(Tag tag)
        {
            Id = tag.Id;
            Name = tag.Name;
            Type = tag.Type;
            Color = tag.Color;
            UserId = tag.UserId;
            User = tag.User != null ? new UserDTO(tag.User) : null;
            Tasks = tag.Tasks != null ? tag.Tasks.Select(t => new TaskTagDTO(t)).ToList() : null;
        }
        public string Name { get; set; }
        public string? Color { get; set; }
        public TagType Type { get; set; }
        public string UserId { get; set; }

        public UserDTO? User { get; set; }
        public List<TaskTagDTO>? Tasks { get; set; }
    }

    public class TagManageDTO : Base
    {

        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string? Color { get; set; }
        public TagType Type { get; set; } = TagType.Task;
        public string? UserId { get; set; }

        public Tag BuildToEntity()
        {
            return new Tag
            {
                Id = this.Id != null ? (Guid)this.Id : new Guid(),
                Name = this.Name,
                Type = this.Type,
                Color = this.Color,
                UserId = this.UserId
            };
        }
    }
}
