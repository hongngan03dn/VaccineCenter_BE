using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccine.Domain.Entities
{
    public class User
    {
        public Guid IdUser { get; set; }

        public Guid? IdRole { get; set; }

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public string? Password { get; set; }

        public int? Status { get; set; }

        public string? Description { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public virtual Role? IdRoleNavigation { get; set; }

        public virtual ICollection<Appointment> AppointmentsIdPatientNavigation { get; set; } = new List<Appointment>();

        public virtual ICollection<Appointment> AppointmentsIdDoctorNavigation { get; set; } = new List<Appointment>();

        public virtual ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();

        public virtual ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

        public virtual ICollection<OffShift> OffShifts { get; set; } = new List<OffShift>();
    }
}
