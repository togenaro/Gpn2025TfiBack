using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Backend_V02.Application.Dtos;
using Backend_V02.Application.Services;

namespace Backend_V02.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatbotController : ControllerBase
{
    private readonly ChatbotService _service;

    public ChatbotController(ChatbotService service)
    {
        _service = service;
    }

    [HttpPost("receive")]
    public async Task<ActionResult<ChatbotOutputDto>> ReceiveMessage([FromBody] ChatbotInputDto input)
    {
        var response = await _service.ProcessMessage(input);
        return Ok(response);
    }
}
