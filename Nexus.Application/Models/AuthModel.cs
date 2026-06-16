using NexusApi.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Models
{
    public class AuthModel
    {
    }
    public class LoginModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class LoginReturnModel
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ValidTo { get; set; }
        public UserDTO? User { get; set; }
    }
}
