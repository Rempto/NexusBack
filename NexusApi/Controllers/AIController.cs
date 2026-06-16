using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusApi.Application.Services.Ollama;

[ApiController]
[Route("[controller]")]
[Authorize("Bearer")]
public class AIController : ControllerBase
{
    private readonly IOllamaService _service;

    public AIController(IOllamaService service)
    {
        _service = service;
    }

    [HttpPost("interpret-task")]
    public async Task<IActionResult> InterpretTask([FromBody] InterpretTaskRequest request)
    {
        try
        {
            var result = await _service.InterpretTaskAsync(request.Input);
            return Ok(new { content = result });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public record InterpretTaskRequest(string Input);