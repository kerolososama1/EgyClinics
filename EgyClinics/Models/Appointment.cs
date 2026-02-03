using EgyClinics.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace EgyClinics.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public AppoinmentStatus Status { get; set; }=AppoinmentStatus.Pending;
        public DateOnly AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
        [ForeignKey("Patient")]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }
        public Payment? Payment { get; set; }
    }
}
