using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vaccine.Application.DTOs;

namespace Vaccine.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetProfileAsync();
        Task<bool> ChangePasswordAsync(ChangePasswordDto request);
    }
}
