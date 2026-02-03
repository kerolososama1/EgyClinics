namespace EgyClinics.Dto
{
    public class CreateDoctorWorkingHoursDto
    {
        public DayOfWeek DaysOfWeek { get; set; }
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
    }
}
