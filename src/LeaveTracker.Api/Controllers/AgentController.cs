using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Services.Copilot;
using Microsoft.AspNetCore.Mvc;

namespace LeaveTracker.Api.Controllers;

[ApiController]
[Route("api/agent")]
public class AgentController(ICopilotService copilot) : ControllerBase
{
    [HttpPost("chat")]
    public async Task<AgentChatResponseDto> Chat(AgentChatRequestDto request, CancellationToken cancellationToken) =>
        await copilot.ChatAsync(request, cancellationToken);
}
