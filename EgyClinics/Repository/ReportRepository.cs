using EgyClinics.Data;
using EgyClinics.Interface;
using EgyClinics.Models;
using Microsoft.EntityFrameworkCore;

namespace EgyClinics.Repository
{
    public class ReportRepository:IReportRepository
    {
        private readonly EgyClinicsDbContext _context;

        public ReportRepository(EgyClinicsDbContext context)
        {
            _context = context;
        }

        public async Task Create(Report report)
        {
            await _context.Reports.AddAsync(report);
        }

        public async Task<Report?> GetById(int id)
        {
            return await _context.Reports
                .Include(r => r.Doctor)
                .Include(r => r.Patient)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<ICollection<Report>> GetByDoctorId(int doctorId)
        {
            return await _context.Reports
                .Where(r => r.DoctorId == doctorId)
                .Include(r => r.Patient)
                .ToListAsync();
        }

        public async Task Update(Report report)
        {
            _context.Reports.Update(report);
        }

        public async Task Delete(Report report)
        {
            _context.Reports.Remove(report);
        }
    }
}
