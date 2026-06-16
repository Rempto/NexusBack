using NexusApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Domain.DTOs
{
    public class TaskTagDTO : Base
    {
        public TaskTagDTO(TaskTag tt)
        {
            Id = tt.Id;
            TaskId = tt.TaskId;
            TagId = tt.TagId;
            CreatedAt = tt.CreatedAt;
            UpdatedAt = tt.UpdatedAt;
            Tag = tt.Tag != null ? new TagDTO(tt.Tag) : null;
            Task = tt.Task != null ? new TaskDTO(tt.Task) : null;
        }

        public Guid TaskId { get; set; }
        public TaskDTO? Task { get; set; }
        public Guid TagId { get; set; }
        public TagDTO? Tag { get; set; }
    }

    public class TaskTagManageDTO 
    {

        public Guid? Id { get; set; }
        public Guid? TaskId { get; set; }
        public Guid? TagId { get; set; }
        //public TagManageDTO? Tag{ get; set; }
        public TaskTag BuildToEntity()
        {
            return new TaskTag
            {
                Id = this.Id != null ? (Guid)this.Id : new Guid(),
                TaskId = this.TaskId != null ? (Guid)this.TaskId : new Guid(),
                TagId = this.TagId != null ? (Guid)this.TagId : new Guid(),
                //Tag = this.Tag != null ? Tag.BuildToEntity() : null,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };
        }
    }
}
