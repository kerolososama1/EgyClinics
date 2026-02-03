namespace EgyClinics.Dto
{
    public class CreateAppointmentDto
    {
            public int DoctorId { get; set; }
            public DateOnly AppointmentDate { get; set; }
            public TimeSpan AppointmentTime { get; set; }
            public string? Notes { get; set; }
    }
}
