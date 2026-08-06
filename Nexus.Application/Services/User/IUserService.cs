using NexusApi.Application.Models;
using NexusApi.Application.Utils.Response;
using NexusApi.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Services.User
{
    public interface IUserService
    {
        Task<ResponseModel> CreateAsync(UserManageDTO dto);
        Task<ResponseModel> CreateAdminAsync();
        Task<ResponseModel> EditAsync(UserManageDTO dto);
        Task<ResponseModel> GetAllReducedAsync();
        Task<ResponseModel> DeleteAsync(string id);
        Task<ResponseModel> GetOneAsync(string id);
        Task<ResponseModel> GetFilteredAndPaginatedAsync(UserFilterAndPaginatedModel model);
    }
}
