
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusApi.Application.Utils.Response;
using NexusApi.Infra.Data;

namespace NexusApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly AppDbContext _db;
        public HealthController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [Route("migrate")]
        public async Task<IActionResult> Migrate()
        {
            await _db.Database.MigrateAsync();
            return Ok("MIgration feita");
        }
    }
}
