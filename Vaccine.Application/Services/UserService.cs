using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        public UserService(ILogger<UserService> logger,
                           ICurrentUserService currentUserService,
                           IRepository<User> userRepository) 
        {
            _logger = logger;
            _userRepository = userRepository;
            _currentUserService = currentUserService;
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
    }
}
