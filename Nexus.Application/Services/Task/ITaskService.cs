using NexusApi.Application.Models;
using NexusApi.Application.Utils.Response;
using NexusApi.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Services.Task
{
    public  interface ITaskService
    {
        Task<ResponseModel> CreateAsync(TaskManageDTO dto,string userId);
        Task<ResponseModel> EditAsync(TaskManageDTO dto);
        Task<ResponseModel> GetAllAsync();
        Task<ResponseModel> DeleteAsync(Guid id);
        Task<ResponseModel> GetOneAsync(Guid id);
        Task<ResponseModel> GetFilteredAndPaginatedAsync(TaskFilterAndPaginatedModel model);
        Task<ResponseModel> UpdateStatusAsync(UpdateStatusModel model,string userId);
    }
}
