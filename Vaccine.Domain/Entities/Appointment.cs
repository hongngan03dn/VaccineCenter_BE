using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccine.Domain.Entities
{
    public class Appointment
    {
        public Guid IdAppointment { get; set; }

        public Guid? IdPatient { get; set; }

        public Guid? IdDoctor { get; set; }

        public Guid? IdVaccine { get; set; }

        public DateTime? AppointmentDate { get; set; }

        public int? Status { get; set; }

        public string? Description { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public virtual User? IdPatientNavigation { get; set; }

        public virtual User? IdDoctorNavigation { get; set; }

        public virtual Vaccine? IdVaccineNavigation { get; set; }
    }
}
