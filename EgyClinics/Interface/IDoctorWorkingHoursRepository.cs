using EgyClinics.Models;

namespace EgyClinics.Interface
{
    public interface IDoctorWorkingHoursRepository
    {
        public Task<bool> IsTimeTaken(int doctorId, DateOnly date, TimeSpan time);
        public Task<bool> IsDoctorAvailable(int doctorId, DateOnly date, TimeSpan time);
        public bool IsTimeInThePast(DateOnly date, TimeSpan time);
        public Task<ICollection<DoctorWorkingHours?>> GetByDoctorId(int id);
        public Task<DoctorWorkingHours?> GetByIdAndDoctorId(int id, int doctorId);

        public Task Create(DoctorWorkingHours workingHours);

        public Task Delete(DoctorWorkingHours workingHours);
    }
}
