using EgyClinics.Data;
using EgyClinics.Interface;
using EgyClinics.Models;
using Microsoft.EntityFrameworkCore;
using System;
using static EgyClinics.Repository.DoctorDaysOffRepository;

namespace EgyClinics.Repository
{
    public class DoctorDaysOffRepository : IDoctorDaysOffRepository
    {
        private readonly EgyClinicsDbContext _context;

        public DoctorDaysOffRepository(EgyClinicsDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(DoctorDayOff dayOff)
        {
            await _context.DoctorDaysOff.AddAsync(dayOff);
        }

        public async Task<bool> ExistsAsync(int doctorId, DateOnly date)
        {
            return await _context.DoctorDaysOff
                .AnyAsync(x => x.DoctorId == doctorId && x.Date == date);
        }

        public async Task<List<DoctorDayOff>> GetByDoctorIdAsync(int doctorId)
        {
            return await _context.DoctorDaysOff
                .Where(x => x.DoctorId == doctorId)
                .OrderBy(x => x.Date)
                .ToListAsync();
        }

        public async Task<DoctorDayOff?> GetByIdAndDoctorIdAsync(int id, int doctorId)
        {
            return await _context.DoctorDaysOff
                .FirstOrDefaultAsync(x => x.Id == id && x.DoctorId == doctorId);
        }

        public async Task DeleteAsync(DoctorDayOff dayOff)
        {
            _context.DoctorDaysOff.Remove(dayOff);
        }
    }
}
