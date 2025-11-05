using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccine.Application.DTOs
{
    public class UserDto
    {
        public Guid IdUser { get; set; }

        public string? FullName { get; set; }

        public string? Email { get; set; }
    }
}
