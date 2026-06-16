using Microsoft.AspNetCore.Mvc;
using NexusApi.Application.Models;
using NexusApi.Application.Services.Task;
using NexusApi.Application.Services.User;
using NexusApi.Application.Utils.Response;
using NexusApi.Domain.DTOs;

namespace NexusApi.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class  UserController : Controller
    {
        private readonly IUserService _service;
        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(UserManageDTO dto)
        {
            return await _service.CreateAsync(dto).GetAsyncResult();
        }


        [HttpPut("edit")]
        public async Task<IActionResult> Edit(UserManageDTO dto)
        {
            return await _service.EditAsync(dto).GetAsyncResult();
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromQuery] string id)
        {
            return await _service.DeleteAsync(id).GetAsyncResult();
        }

        [HttpGet("get-one")]
        public async Task<IActionResult> GetOne([FromQuery] string id)
        {
            return await _service.GetOneAsync(id).GetAsyncResult();
        }

        [HttpGet("get-all-reduced")]
        public async Task<IActionResult> GetAllReduced()
        {
            return await _service.GetAllReducedAsync().GetAsyncResult();
        }

        [HttpPost("filtered-and-paginated")]
        public async Task<IActionResult> GetFilteredAndPaginated(UserFilterAndPaginatedModel model)
        {
            return await _service.GetFilteredAndPaginatedAsync(model).GetAsyncResult();
        }

    }
}
