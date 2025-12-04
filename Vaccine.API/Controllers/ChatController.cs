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
        [HttpGet("History/{idSession}")]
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
                    return BadRequest("Question cannot be empty.");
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
        [HttpDelete("Delete/{idSession}")]
        public async Task<IActionResult> DeleteSession(Guid idSession)
        {
            try
            {
                if (idSession == Guid.Empty)
                {
                    return BadRequest("Invalid session ID.");
                }
                var result = await _chatService.DeleteChatSessionAsync(idSession);

                if (result)
                {
                    return Ok(new { Message = "Chat session deleted successfully." });
                }
                else
                {
                    return BadRequest("Unable to delete chat session.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Message: {ex.Message} \n InnerException: {ex.InnerException}");
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("DeleteMessage/{idMessage}")]
        public async Task<IActionResult> DeleteMessage(Guid idMessage)
        {
            try
            {
                if (idMessage == Guid.Empty)
                {
                    return BadRequest("Invalid message ID.");
                }
                var result = await _chatService.DeleteMessageAsync(idMessage);
                if (result)
                {
                    return Ok(new { Message = "Chat message deleted successfully." });
                }
                else
                {
                    return BadRequest("Unable to delete chat message.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Message: {ex.Message} \n InnerException: {ex.InnerException}");
                return BadRequest(ex.Message);
            }
        }

    }
}
