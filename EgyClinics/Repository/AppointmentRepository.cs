using EgyClinics.Data;
using EgyClinics.Enums;
using EgyClinics.Interface;
using EgyClinics.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EgyClinics.Repository
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly EgyClinicsDbContext context;

        public AppointmentRepository(EgyClinicsDbContext context)
        {
            this.context = context;
        }
        public async Task Create(Appointment appointment)
        {

            await context.Appointments.AddAsync(appointment);
        }
        public async Task<List<Appointment>> GetByDoctorAndDateAsync(int doctorId, DateOnly date)
        {
            return await context.Appointments
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate == date)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync();
        }
        public async Task<Appointment?> GetById(int id)
        {
            var appointment = await context.Appointments.
                Include(a => a.Doctor).
                Include(a => a.Patient).
                Include(a => a.Payment).
                FirstOrDefaultAsync(c => c.Id == id);
            return appointment;
        }
        public void Delete(Appointment appointment)
        {
            context.Appointments.Remove(appointment);
        }

        public async Task<ICollection<Appointment>> ShowAllAppointment()
        {
            var appointments = await context.Appointments.
                 Include(a => a.Doctor).
                 Include(a => a.Patient).
                 Include(a => a.Payment).ToListAsync();
               ;
            return appointments;
        }

        public async Task<ICollection<Appointment>> GetAppointmentsByDoctorId(int doctorId)
        {
            return await context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .Include(a => a.Patient)
                .Include(a => a.Payment)
                .ToListAsync();
        }
        public async Task<ICollection<Appointment>> GetAppointmentsByPatientId(int patientId)
        {
            return await context.Appointments
                .Where(a => a.PatientId == patientId)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Clinic)
                .Include(a => a.Payment)
                .ToListAsync();
        }

        public void Update(Appointment appointment)
        {
            context.Appointments.Update(appointment);
        }

        public async Task UpdateStatus(int appointmentId, AppoinmentStatus newStatus)
        {
            var appointment = await context.Appointments
                .FirstOrDefaultAsync(a => a.Id == appointmentId);
            if (appointment != null)
            {
                appointment.Status = newStatus;
            }
        }

       
    }
}
