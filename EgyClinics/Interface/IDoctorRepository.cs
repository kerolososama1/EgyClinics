using EgyClinics.Models;

namespace EgyClinics.Interface
{
    public interface IDoctorRepository
    {
        public Task<ICollection<Doctor>> GetAll();
        public Task<Doctor?> GetById(int id);
        public Task<ICollection<Doctor>> GetByClinicId(int clinicId);
        public void Update(Doctor doctor);
        public Task<Doctor?> GetDoctorByUserId(string userId);
    }
}
