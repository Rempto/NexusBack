using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusApi.Application.Models;
using NexusApi.Application.Services.Project;
using NexusApi.Application.Utils.Response;
using NexusApi.Domain.DTOs;
using System.Security.Claims;

namespace NexusApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize("Bearer")]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _service;
        public ProjectController(IProjectService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(ProjectManageDTO dto)
        {
            return await _service.CreateAsync(dto).GetAsyncResult();
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Edit(ProjectManageDTO dto)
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

        [HttpGet("get-by-name")]
        public async Task<IActionResult> GetByName([FromQuery] string name)
        {
            return await _service.GetByNameAsync(name).GetAsyncResult();
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            return await _service.GetAllAsync().GetAsyncResult();
        }

        [HttpGet("get-all-reduced")]
        public async Task<IActionResult> GetAllReduced()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            return await _service.GetAllReducedAsync(userId).GetAsyncResult();
        }

        [HttpPost("filtered-and-paginated")]
        public async Task<IActionResult> GetFilteredAndPaginated(ProjectFilterAndPaginatedModel model)
        {
            return await _service.GetFilteredAndPaginatedAsync(model).GetAsyncResult();
        }

    }
}
