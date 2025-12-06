using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Vaccine.Application.DTOs;
using Vaccine.Application.Interfaces;
using Vaccine.Domain.Constants;
using Vaccine.Domain.Entities;
using Vaccine.Domain.Interfaces;

namespace Vaccine.Application.Services
{
    public class UserService : IUserService
    {
        private readonly ILogger<UserService> _logger;
        private readonly IRepository<User> _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(ILogger<UserService> logger,
                           ICurrentUserService currentUserService,
                           IRepository<User> userRepository,
                           IPasswordHasher<User> passwordHasher) 
        {
            _logger = logger;
            _userRepository = userRepository;
            _currentUserService = currentUserService;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserDto> GetProfileAsync()
        {
            Guid idUser = Guid.Parse(_currentUserService.IdUser);
            var user = await _userRepository.FirstOrDefaultAsync(x => x.IdUser == idUser && x.Status == (int)CommonStatus.Active);
            if (user == null)
            {
                throw new Exception("User was not found");
            }
            var userDto = new UserDto()
            {
                IdUser = user.IdUser,
                Email = user.Email,
                FullName = user.FullName,
            };
            return userDto;
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordDto request)
        {
            if (request.NewPassword != request.ConfirmNewPassword)
            {
                throw new Exception("New password confirmation does not match.");
            }

            Guid idUser = Guid.Parse(_currentUserService.IdUser);
            var user = await _userRepository.FirstOrDefaultAsync(x => x.IdUser == idUser && x.Status == (int)CommonStatus.Active);

            if (user == null)
            {
                throw new Exception("User not found or inactive.");
            }
            var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.Password, request.OldPassword);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                throw new Exception("Old password is incorrect.");
            }
            user.Password = _passwordHasher.HashPassword(user, request.NewPassword);

            user.UpdatedDate = DateTime.UtcNow;
            user.UpdatedBy = idUser.ToString();

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            _logger.LogInformation($"User {idUser} changed password successfully.");
            return true;
        }
    }
}