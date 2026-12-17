using System.Security.Claims;
using BlackAuraCoffee.Api.DTOs;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlackAuraCoffee.Api.Controllers;

[ApiController]
[Route("api/assistant")]
[Authorize]
public class AssistantController : ControllerBase
{
    private readonly IAssistantService _assistantService;

    public AssistantController(IAssistantService assistantService)
    {
        _assistantService = assistantService;
    }

    [HttpGet("quota")]
    public async Task<ActionResult<AssistantQuotaDto>> GetQuota()
    {
       var quota = await _assistantService.GetQuotaAsync(GetUserId());
        return Ok(quota);
    }

    [HttpPost("chat")]
    public async Task<ActionResult<AssistantChatResponseDto>> Chat([FromBody] AssistantChatRequestDto request)
    {
        var chat = await _assistantService.ChatAsync(GetUserId(), request);
        return Ok(chat);
    }
    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

}
