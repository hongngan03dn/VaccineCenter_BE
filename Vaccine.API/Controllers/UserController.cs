using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Vaccine.Application.DTOs;
using Vaccine.Application.Interfaces;
using Vaccine.Application.Services;

namespace Vaccine.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserService _userService;

        public UserController(ILogger<UserController> logger,
                              IUserService userService) 
        {
            _logger = logger;
            _userService = userService;
        }

        [HttpGet("GetProfile")]
        public async Task<IActionResult> GetProfileAsync()
        {
            try
            {
                var user = await _userService.GetProfileAsync();
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Message: {ex.Message} \n InnerException: {ex.InnerException}");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request)
        {
            try
            {
                await _userService.ChangePasswordAsync(request);
                return Ok(new { message = "Password changed successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Change password failed");
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
