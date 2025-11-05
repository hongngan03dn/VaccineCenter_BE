using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccine.Domain.Entities
{
    public class MedicalRecord
    {
        public Guid IdMedicalRecord { get; set; }

        public Guid? IdUser { get; set; }

        public string? Blood { get; set; }

        public DateTime? DOB { get; set; }

        public int? Gender { get; set; }

        public int? PrenancyStatus { get; set; }

        public string? Allergy { get; set; }

        public string? Comorbidity { get; set; }

        public int? Status { get; set; }

        public string? Description { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public virtual User? IdUserNavigation { get; set; }

        public virtual ICollection<VaccineHistory> VaccineHistorys { get; set; } = new List<VaccineHistory>();

    }
}
