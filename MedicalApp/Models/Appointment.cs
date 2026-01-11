using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalApp.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        [ForeignKey("Patient")] 
        public int PatientId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public virtual Doctor? Doctor { get; set; }
        public virtual Patient? Patient { get; set; }
    }
}
