using AI_Service.Models.DTOs;
using AI_Service.Services.Assitant.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AI_Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AssistantController: ControllerBase
    {
        private readonly IAssistantService _assitantService;

        public AssistantController(IAssistantService assistantService)
        {
            _assitantService = assistantService;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] AssistantMessageDTO request, CancellationToken cancellationToken)
        {
            if(string.IsNullOrWhiteSpace(request.Message)
            {
                return BadRequest("El mensaje no puede estar vacío.");
            }

            var response = await _assitantService.SendMessageAsync(request.Message, User, cancellationToken);

            return Ok(new { response });
        }
    }
}
