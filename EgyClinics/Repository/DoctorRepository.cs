using EgyClinics.Data;
using EgyClinics.Interface;
using EgyClinics.Models;
using Microsoft.EntityFrameworkCore;

namespace EgyClinics.Repository
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly EgyClinicsDbContext context;

        public DoctorRepository(EgyClinicsDbContext context)
        {
            this.context = context;
        }

        public async Task<ICollection<Doctor>> GetAll()
        {
            return await context.Doctors
                .Include(d => d.Clinic)
                .ToListAsync();
        }
        public async Task<Doctor?> GetDoctorByUserId(string userId)
        {
            return await context.Doctors
                .Include(d => d.Appointments)
                    .ThenInclude(a => a.Patient)
                .Include(d => d.Appointments)
                    .ThenInclude(a => a.Payment)
                .FirstOrDefaultAsync(d => d.UserId == userId);
        }
        public async Task<Doctor?> GetById(int id)
        {
            return await context.Doctors
                .Include(d => d.Clinic)
                .Include(d => d.DoctorWorkingHours)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
        public async Task<ICollection<Doctor>> GetByClinicId(int clinicId)
        {
            return await context.Doctors
                .Where(d => d.ClinicId == clinicId)
                .ToListAsync();
        }
        public async Task Update(Doctor doctor)
        {
            context.Doctors.Update(doctor);
        }
    }
}
