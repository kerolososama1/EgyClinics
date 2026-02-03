using EgyClinics.Enums;

namespace EgyClinics.Dto
{
    public class DoctorAppointmentDto
    {
            public int Id { get; set; }
            public DateOnly AppointmentDate { get; set; }
            public TimeSpan AppointmentTime { get; set; }
            public AppoinmentStatus Status { get; set; }
            public PatientDto? Patient { get; set; }
            public PaymentInfoDto? Payment { get; set; }
    }
}
