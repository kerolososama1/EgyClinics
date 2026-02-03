namespace EgyClinics.Dto
{
    public class DoctorDaysOffDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public string? Reason { get; set; }
    }
}
