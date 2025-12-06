using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Vaccine.Application.DTOs;
using Vaccine.Application.Interfaces;

namespace Vaccine.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenController : ControllerBase
    {
        private readonly ILogger<AuthenController> _logger;
        private readonly IConfiguration _config;
        private readonly IAuthenService _authenService;

        public AuthenController(ILogger<AuthenController> logger,
                                IConfiguration config,
                                IAuthenService authenService)
        {
            _logger = logger;
            _config = config;
            _authenService = authenService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterAsync(RegisterDto request)
        {
            try
            {
                var user = await _authenService.RegisterAsync(request);
                string role = await _authenService.GetRoleByIdUser(user.IdUser);
                var token = GenerateJwtToken(user.IdUser, user.Email, role);
                return Ok(new { token });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Message: {ex.Message} \n InnerException: {ex.InnerException}");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> LoginAsync(LoginDto request)
        {
            try
            {
                var user = await _authenService.LoginAsync(request);
                string role = await _authenService.GetRoleByIdUser(user.IdUser);
                var token = GenerateJwtToken(user.IdUser, user.Email, role);
                return Ok(new { token });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Message: {ex.Message} \n InnerException: {ex.InnerException}");
                return BadRequest(ex.Message);
            }
        }
        private string GenerateJwtToken(Guid idUser, string email, string role)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, idUser.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(ClaimTypes.Role, role)
                //new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiresInMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPasswordAsync([FromBody] ForgotPasswordDto request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Email))
                {
                    return BadRequest("Email không được để trống.");
                }
                await _authenService.ForgotPasswordAsync(request.Email);

                return Ok(new { message = "Đổi mật khẩu thành công, mật khẩu mới đã được gửi đến hộp thư của bạn." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Message: {ex.Message} \n InnerException: {ex.InnerException}");
                return BadRequest(ex.Message);
            }
        }
    }
}
