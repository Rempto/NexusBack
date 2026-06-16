using Microsoft.AspNetCore.Identity;
using NexusApi.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NexusApi.Domain.Entities
{
    public class User : IdentityUser<string>
    {
        [MaxLength(100)]
        public string FirstName { get; set; } = "";
        [MaxLength(100)]
        public string LastName { get; set; } = "";
        [MaxLength(100)]
        public string Document { get; set; } = "";
        public eUserType Type { get; set; } = eUserType.User;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public List<Task>? Tasks { get; set; } 
        public List<Project>? Projects { get; set; } 
        public List<Tag>? Tags { get; set; }


        public UserDTO ToDto()
        {
            return new UserDTO
            {
                Id = this.Id,
                Email = this.Email!,
                FirstName = this.FirstName,
                LastName = this.LastName,
                Type = this.Type,
                PhoneNumber = this.PhoneNumber,
            };
        }

        public enum eUserType
        {
            Admin,
            User
        }

    }
}