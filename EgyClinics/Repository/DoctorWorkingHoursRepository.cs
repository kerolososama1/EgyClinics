using EgyClinics.Data;
using EgyClinics.Dto;
using EgyClinics.Enums;
using EgyClinics.Interface;
using EgyClinics.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace EgyClinics.Repository
{
    public class DoctorWorkingHoursRepository : IDoctorWorkingHoursRepository
    {
        private readonly EgyClinicsDbContext context;

        public DoctorWorkingHoursRepository(EgyClinicsDbContext context)
        {
            this.context = context;
        }
        public async Task<bool> IsDoctorAvailable(int doctorId, DateOnly date, TimeSpan time)
        {
           var day=date.DayOfWeek;
           var doctorworkinghours=await context.DoctorWorkingHours.FirstOrDefaultAsync(d=>d.DoctorId==doctorId&&d.DaysOfWeek==day);
            if (doctorworkinghours == null)
            {
                return false;
            }
            var isDayOff = await context.DoctorDaysOff
                .AnyAsync(x => x.DoctorId == doctorId && x.Date == date);

            if (isDayOff)
            {
                return false;
            }

            var isavailable = (doctorworkinghours.Start<=time)&&(doctorworkinghours.End>=time);
            return isavailable;
        }

        public bool IsTimeInThePast(DateOnly date, TimeSpan time)
        {
            var now = DateTime.Now;
            if (date < DateOnly.FromDateTime(now))
            {
                return true;
            }
            if (date == DateOnly.FromDateTime(now) && time <= now.TimeOfDay)
            {
                return true;
            }
            return false;
        }
        public async Task<DoctorWorkingHours?> GetByIdAndDoctorId(int id, int doctorId)
        {
            return await context.DoctorWorkingHours
                .FirstOrDefaultAsync(x => x.Id == id && x.DoctorId == doctorId);
        }
        public async Task<ICollection<DoctorWorkingHours>> GetByDoctorId(int doctorId)
        {
            return await context.DoctorWorkingHours
                .Where(w => w.DoctorId == doctorId)
                .ToListAsync();
        }
        public async Task Create(DoctorWorkingHours workingHours)
        {
            await context.DoctorWorkingHours.AddAsync(workingHours);
        }
        public async Task Delete(DoctorWorkingHours workingHours)
        {
            context.DoctorWorkingHours.Remove(workingHours);
        }
        public async Task<bool> IsTimeTaken(int doctorId, DateOnly date, TimeSpan time)
        {
            var appointment = await context.Appointments.AnyAsync(d => d.DoctorId == doctorId && d.AppointmentDate== date && d.AppointmentTime == time&&d.Status!=AppoinmentStatus.Cancelled);
            return appointment;
        }
    }
}
