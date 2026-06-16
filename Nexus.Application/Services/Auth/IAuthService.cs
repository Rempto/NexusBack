using NexusApi.Application.Models;
using NexusApi.Application.Utils.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Services.Auth
{
    public interface IAuthService
    {
        Task<ResponseModel> LoginAsync(LoginModel model);
    }
}
