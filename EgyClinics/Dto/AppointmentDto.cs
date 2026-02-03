using EgyClinics.Enums;

namespace EgyClinics.Dto
{
    public class AppointmentDto
    {
        public int Id { get; internal set; }
        public string FName { get;  set; }
        public string LName { get;  set; }
        public AppoinmentStatus Status { get; set; } = AppoinmentStatus.Pending;
        public DateOnly AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
        
    }
}
