using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EgyClinics.Models
{
    public class DoctorWorkingHours
    {
        [Key]
        public int Id { get; set; }
        public DayOfWeek DaysOfWeek { get; set; }
        public TimeSpan Start {  get; set; }
        public TimeSpan End { get; set; }
        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
    }
}
