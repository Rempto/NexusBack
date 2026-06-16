using NexusApi.Application.Models;
using NexusApi.Application.Utils.Response;
using NexusApi.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Services.Project
{
    public interface IProjectService
    {
        Task<ResponseModel> CreateAsync(ProjectManageDTO dto);
        Task<ResponseModel> EditAsync(ProjectManageDTO dto);
        Task<ResponseModel> GetAllAsync();
        Task<ResponseModel> GetAllReducedAsync(string userId);
        Task<ResponseModel> DeleteAsync(Guid id);
        Task<ResponseModel> GetOneAsync(Guid id);
        Task<ResponseModel> GetByNameAsync(string name);
        Task<ResponseModel> GetFilteredAndPaginatedAsync(ProjectFilterAndPaginatedModel model);
    }
}
