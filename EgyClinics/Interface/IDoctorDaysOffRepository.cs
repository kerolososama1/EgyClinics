using EgyClinics.Models;

namespace EgyClinics.Interface
{
    public interface IDoctorDaysOffRepository
    {
            Task AddAsync(DoctorDayOff dayOff);
            Task<bool> ExistsAsync(int doctorId, DateOnly date);
            Task<List<DoctorDayOff>> GetByDoctorIdAsync(int doctorId);
            Task<DoctorDayOff?> GetByIdAndDoctorIdAsync(int id, int doctorId);
            Task DeleteAsync(DoctorDayOff dayOff);
    }
}
