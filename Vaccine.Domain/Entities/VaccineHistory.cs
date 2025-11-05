using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccine.Domain.Entities
{
    public class VaccineHistory
    {
        public Guid IdVaccineHistory { get; set; }

        public Guid? IdMedicalRecord { get; set; }

        public Guid? IdVaccine { get; set; }

        public DateTime? VaccinationDate { get; set; }

        public string? PreVaccinationCheck { get; set; }

        public string? PostVaccinationCheck { get; set; }

        public int? Status { get; set; }

        public string? Description { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public virtual MedicalRecord? IdMedicalRecordNavigation { get; set; }

        public virtual Vaccine? IdVaccineNavigation { get; set; }
    }
}
