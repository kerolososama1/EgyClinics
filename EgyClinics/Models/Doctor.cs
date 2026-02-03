using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EgyClinics.Models
{
    public class Doctor
    {
        [Key]
        public int Id { get; set; }
        public string FName {  get; set; }
        public string LName { get; set; }
        public string Specialization { get; set; }
        public string Phone {  get; set; }
        public string Bio { get; set; }
        [ForeignKey("Clinic")]
        public int ClinicId { get; set; }
        public Clinic? Clinic { get; set; }
        [ForeignKey("ApplicationUser")]
        public string UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Report> Reports { get; set; } = new List<Report>();
        public ICollection<DoctorWorkingHours> DoctorWorkingHours { get; set; } = new List<DoctorWorkingHours>();
        public ICollection<DoctorDayOff> doctorDayOffs { get; set; } = new List<DoctorDayOff>();

    }
}
