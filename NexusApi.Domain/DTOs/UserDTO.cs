using NexusApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static NexusApi.Domain.Entities.User;

namespace NexusApi.Domain.DTOs
{
    public class UserDTO
    {
        public UserDTO() { }
        public UserDTO(User user)
        {
            Id = user.Id;
            Name = $"{FirstName} {LastName}";
            Email = user.Email;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Type = user.Type;
            PhoneNumber = user.PhoneNumber;
            Document = user.Document;
        }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Document { get; set; }
        public string? PhoneNumber { get; set; }
        public eUserType Type { get; set; }
        public UserDTO ToDTO()
        {
            return new UserDTO
            {
                Id = this.Id,
                Email = this.Email!,
                FirstName = this.FirstName,
                LastName = this.LastName,
                Type = this.Type,
                PhoneNumber = this.PhoneNumber,
                Name = $"{FirstName} {LastName}"
            };
        }

    }

    public class UserManageDTO
    {
        public string? Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public eUserType Type { get; set; } = eUserType.User;
        public string? Password { get; set; }

        public Entities.User BuildToEntity()
        {
            return new Entities.User()
            {
                Id = this.Id != null ? (string)this.Id : null,
                Email = this.Email,
                FirstName = this.FirstName,
                LastName = this.LastName,
                PhoneNumber = this.PhoneNumber,
                Type = this.Type,
                UserName = this.Email,
                
            };
        }
    }

    public class UserReducedDTO
    {
        public UserReducedDTO() { }
        public UserReducedDTO(User user)
        {
            Id = user.Id;
            Name = $"{user.FirstName} {user.LastName}" ;
            Email = user.Email;
            FirstName = user.FirstName;
            LastName = user.LastName;
        }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
}
