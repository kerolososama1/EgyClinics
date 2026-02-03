using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EgyClinics.Models
{
    public class Report
    {
        [Key]
            public int Id { get; set; }
            public DateTime CreatedAt { get; set; }
            public string Description { get; set; }
            [ForeignKey("Doctor")]
            public int DoctorId { get; set; }
            public Doctor? Doctor { get; set; }
            [ForeignKey("Patient")]
            public int PatientId { get; set; }
            public Patient? Patient { get; set; }
    }
}
