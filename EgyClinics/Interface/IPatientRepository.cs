using EgyClinics.Models;

namespace EgyClinics.Interface
{
    public interface IPatientRepository
    {
        public Task<Patient> GetPatientById(string id);
        public Task<Patient?> GetPatientByUserId(string userId);
        public Task<ICollection<Patient>> GetAllPatient();
        public Task Update(Patient patient);
        public Task<Patient> GetbyId(int id);
    }
}
