using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccine.Domain.Entities
{
    public class Role
    {
        public Guid IdRole { get; set; }

        public string? Name { get; set; }

        public int? Status { get; set; }

        public string? Description { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}
