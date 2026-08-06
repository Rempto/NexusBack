using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusApi.Application.Models;
using NexusApi.Application.Services.Auth;
using NexusApi.Application.Services.Task;
using NexusApi.Application.Utils.Response;
using NexusApi.Domain.DTOs;
using System.Security.Claims;

namespace NexusApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize("Bearer")]
    public class TaskController : Controller
    {
        private readonly ITaskService _service;
        public TaskController(ITaskService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(TaskManageDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            return await _service.CreateAsync(dto,userId).GetAsyncResult();
        }


        [HttpPut("edit")]
        public async Task<IActionResult> Edit(TaskManageDTO dto)
        {
            return await _service.EditAsync(dto).GetAsyncResult();
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromQuery] Guid id)
        {
            return await _service.DeleteAsync(id).GetAsyncResult();
        }

        [HttpGet("get-one")]
        public async Task<IActionResult> GetOne([FromQuery] Guid id)
        {
            return await _service.GetOneAsync(id).GetAsyncResult();
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            return await _service.GetAllAsync().GetAsyncResult();
        }

        [HttpPost("filtered-and-paginated")]
        public async Task<IActionResult> GetFilteredAndPaginated(TaskFilterAndPaginatedModel model)
        {
            return await _service.GetFilteredAndPaginatedAsync(model).GetAsyncResult();
        }

        [HttpPut("git update-status")]
        public async Task<IActionResult> UpdateStatus(UpdateStatusModel model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            return await _service.UpdateStatusAsync(model, userId).GetAsyncResult();
        }
    }
}
