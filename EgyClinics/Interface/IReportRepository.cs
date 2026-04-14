using EgyClinics.Models;

namespace EgyClinics.Interface
{
    public interface IReportRepository
    {
        public Task Create(Report report);
        public Task<Report?> GetById(int id);
        public Task<ICollection<Report>> GetByDoctorId(int doctorId);
        public void Update(Report report);
        public void Delete(Report report);
    }
}
