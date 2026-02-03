using EgyClinics.Models;

namespace EgyClinics.Interface
{
    public interface IReportRepository
    {
        public Task Create(Report report);
        public Task<Report?> GetById(int id);
        public Task<ICollection<Report>> GetByDoctorId(int doctorId);
        public Task Update(Report report);
        public Task Delete(Report report);
    }
}
