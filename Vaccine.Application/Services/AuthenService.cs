using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using Vaccine.Application.DTOs;
using Vaccine.Application.Interfaces;
using Vaccine.Domain.Constants;
using Vaccine.Domain.Entities;
using Vaccine.Domain.Interfaces;

namespace Vaccine.Application.Services
{
    public class AuthenService : IAuthenService
    {
        private readonly ILogger<AuthenService> _logger;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IEmailService _emailService;

        public AuthenService(ILogger<AuthenService> logger,
                             IPasswordHasher<User> passwordHasher,
                             IRepository<User> userRepository, 
                             IRepository<Role> roleRepository,
                             IEmailService emailService) 
        {
            _logger = logger;
            _passwordHasher = passwordHasher;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _emailService = emailService;
        }

        public async Task<User> RegisterAsync(RegisterDto request)
        {
            var isExisted = await _userRepository.AnyAsync(x => x.Email == request.Email && x.Status == (int)CommonStatus.Active);
            if (isExisted)
            {
                throw new Exception("Email already exists.");
            }

            var role = await _roleRepository.FirstOrDefaultAsync(x => x.Name == RoleName.Patient && x.Status == (int)CommonStatus.Active);
            if (role == null)
            {
                throw new Exception("Role is invalid.");
            }

            User user = new User();
            user.IdUser = Guid.NewGuid();
            user.IdRole = role.IdRole;
            user.FullName = request.FullName;
            user.Email = request.Email;
            user.Password = _passwordHasher.HashPassword(user, request.Password);
            user.Status = (int)CommonStatus.Active;
            user.CreatedDate = DateTime.UtcNow;

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return user;
        }

        public async Task<User> LoginAsync(LoginDto request)
        {
            var user = await _userRepository.FirstOrDefaultAsync(x => x.Email == request.Email && x.Status == (int)CommonStatus.Active);
            if (user == null)
            {
                throw new Exception("User was nnot found.");
            }

            var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.Password, request.Password);

            if (verifyResult == PasswordVerificationResult.Failed)
                throw new Exception("User was not found.");

            return user;
        }

        public async Task<string> GetRoleByIdUser(Guid idUser)
        {
            var user = await _userRepository.FirstOrDefaultAsync(x => x.IdUser == idUser && x.Status == (int)CommonStatus.Active, 
                                                                 x => x.Include(u => u.IdRoleNavigation));
            if (user == null || user.IdRoleNavigation == null)
            {
                throw new Exception("User was not found.");
            }

            return user.IdRoleNavigation.Name;
        }
        public async Task ForgotPasswordAsync(string email)
        {
            var user = await _userRepository.FirstOrDefaultAsync(x => x.Email == email && x.Status == (int)CommonStatus.Active);

            if (user == null)
            {
                throw new Exception("Email không tồn tại trong hệ thống.");
            }
            string newPassword = GenerateRandomPassword(8); 
            user.Password = _passwordHasher.HashPassword(user, newPassword);

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
            string subject = "Thông báo mật khẩu mới";

            string body = $@"
            Xin chào {user.FullName},<br/><br/>

            Mật khẩu của bạn đã được hệ thống đặt lại thành công.<br/>
            Mật khẩu mới của bạn là: <b>{newPassword}</b><br/><br/>

            Vui lòng đăng nhập và thay đổi mật khẩu ngay lập tức để đảm bảo an toàn tài khoản.<br/><br/>

            Trân trọng,<br/>
            VaxBot-Tư vấn Vaccine
            ";


            try
            {
                await _emailService.SendEmailAsync(email, subject, body);
                _logger.LogInformation($"Sent new random password to {email}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send password email to {email}");
                throw new Exception("Password reset, but failed to send email. Please contact support.");
            }
        }
        private string GenerateRandomPassword(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
