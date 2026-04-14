using EgyClinics.Data;
using EgyClinics.Interface;
using EgyClinics.Models;
using Microsoft.EntityFrameworkCore;

namespace EgyClinics.Repository
{
    public class PatientRepository : IPatientRepository
    {
        private readonly EgyClinicsDbContext Context;
        public PatientRepository(EgyClinicsDbContext egyClinicsDbContext)
        {
            this.Context = egyClinicsDbContext;
        }
        public void Update(Patient patient)
        {
            Context.Patients.Update(patient);
        }
        public async Task<Patient?> GetPatientById(string id)
        {
            var patient = await Context.Patients.FirstOrDefaultAsync(c => c.UserId == id);
            return patient!;
        }
        public async Task<Patient?> GetPatientByUserId(string userId)
        {
            return await Context.Patients
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Doctor)
                        .ThenInclude(d => d.Clinic)
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Payment)
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<ICollection<Patient>> GetAllPatient()
        {
            var patients = await Context.Patients.ToListAsync();
            return patients;
        }

        public async Task<Patient?> GetbyId(int id)
        {
            var patient=await Context.Patients.FirstOrDefaultAsync(p=>p.Id == id);
                return patient;
        }
    }
}
