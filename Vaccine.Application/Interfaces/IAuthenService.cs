using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vaccine.Application.DTOs;
using Vaccine.Domain.Entities;

namespace Vaccine.Application.Interfaces
{
    public interface IAuthenService
    {
        Task<User> RegisterAsync(RegisterDto request);

        Task<User> LoginAsync(LoginDto request);
        Task<string> GetRoleByIdUser(Guid idUser);
        Task ForgotPasswordAsync(string email);
    }
}
