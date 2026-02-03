namespace EgyClinics.Dto
{
    public class UpdateAppointmentDto
    {
        public int Id { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string? Notes { get; set; }
        public int DoctorId { get; set; }
    }
}
