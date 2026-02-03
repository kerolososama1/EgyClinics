namespace EgyClinics.Models
{
    public class DoctorDayOff
    {
            public int Id { get; set; }

            public int DoctorId { get; set; }
            public Doctor? Doctor { get; set; } = null!;

            public DateOnly Date { get; set; }

            public string? Reason { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
