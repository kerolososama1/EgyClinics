namespace EgyClinics.Dto
{
    public class DoctorWorkingHoursDto
    {
        public int Id { get; set; }
        public DayOfWeek DaysOfWeek { get; set; }
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
       
    }
}
