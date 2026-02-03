using EgyClinics.Models;
using Microsoft.AspNetCore.Mvc;

namespace EgyClinics.Interface
{
    public interface IClinicRepository
    {
        public Task Create(Clinic clinic);
        public Task<ICollection<Clinic>> ViewAllClinics();
        public Task<Clinic> GetById(int id);
        public Task Remove(Clinic clinic);
        public Task Update(Clinic clinic);
    }
}
