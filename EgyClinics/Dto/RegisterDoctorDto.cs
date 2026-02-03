using System.ComponentModel.DataAnnotations;

namespace EgyClinics.Dto
{
    public class RegisterDoctorDto
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string FName { get; set; }

        [Required]
        public string LName { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Specialization { get; set; }

        [Required]
        public int ClinicId { get; set; }
        [Required]
        public string Bio { get; set; }

    }
}
