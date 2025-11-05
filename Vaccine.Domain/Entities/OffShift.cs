using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccine.Domain.Entities
{
    public class OffShift
    {
        public Guid IdOffShift { get; set; }

        public Guid? IdUser { get; set; }

        public DateTime? OffDate { get; set; }

        public int? StartShift { get; set; }

        public int? EndShift { get; set; }

        public int? Status { get; set; }

        public string? Description { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public virtual User? IdUserNavigation { get; set; }

    }
}
