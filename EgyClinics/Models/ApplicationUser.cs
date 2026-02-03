using Microsoft.AspNetCore.Identity;

namespace EgyClinics.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string FName { get; set; }
        public string LName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Doctor? Doctor { get; set; }
        public Patient? Patient { get; set; }
    }
}
