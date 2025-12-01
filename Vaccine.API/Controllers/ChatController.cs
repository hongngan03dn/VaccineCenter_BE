using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vaccine.Application.DTOs;
using Vaccine.Application.Interfaces;
using Vaccine.Application.Services;

namespace Vaccine.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {

        private readonly ILogger<ChatController> _logger;
        private readonly IChatService _chatService;

        public ChatController(ILogger<ChatController> logger, IChatService chatService)
        {
            _logger = logger;
            _chatService = chatService;
        }
        [HttpGet("GetChatSessions")]
        public async Task<IActionResult> GetSessions()
        {
            try
            {
                var result = await _chatService.GetUserChatSessionsAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Message: {ex.Message} \n InnerException: {ex.InnerException}");
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("History/{sessionId}")]
        public async Task<IActionResult> GetHistory(Guid idSession)
        {
            try
            {
                var result = await _chatService.GetChatHistoryAsync(idSession);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Message: {ex.Message} \n InnerException: {ex.InnerException}");
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Ask")]
        public async Task<IActionResult> Ask([FromBody] AskRequestDto request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Question))
                {
                    return BadRequest("Câu hỏi không được để trống.");
                }
                var result = await _chatService.AskQuestionAsync(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Message: {ex.Message} \n InnerException: {ex.InnerException}");
                return BadRequest(ex.Message);
            }
        }
    }
}
