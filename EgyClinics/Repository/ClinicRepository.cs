using EgyClinics.Data;
using EgyClinics.Interface;
using EgyClinics.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgyClinics.Repository
{
    public class ClinicRepository : IClinicRepository
    {
        private readonly EgyClinicsDbContext Context;

        public ClinicRepository(EgyClinicsDbContext egyClinicsDbContext)
        {
            this.Context = egyClinicsDbContext;
        }
        public async Task Create(Clinic clinic)
        {
            await Context.Clinics.AddAsync(clinic);

        }

        public void Remove(Clinic clinic)
        {
                 Context.Clinics.Remove(clinic);

        }

        public async Task<Clinic?> GetById(int id)
        {
            var clinic =await Context.Clinics.Include(d => d.Doctors).FirstOrDefaultAsync(c => c.Id == id);
            
            return clinic;
        }

        public void Update(Clinic clinic)
        {
             Context.Clinics.Update(clinic);
        }

        public async Task<ICollection<Clinic>> ViewAllClinics()
        {
            var clinics=await Context.Clinics.Include(d=>d.Doctors).ToListAsync();
            return clinics;
        }

        
    }
}
