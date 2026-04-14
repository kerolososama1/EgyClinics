using EgyClinics.Enums;
using EgyClinics.Models;

namespace EgyClinics.Interface
{
    public interface IAppointmentRepository
    {
        public Task<ICollection<Appointment>> ShowAllAppointment();
        public Task<Appointment?> GetById(int id);
        public Task<ICollection<Appointment>> GetAppointmentsByDoctorId(int doctorId);
        public Task<ICollection<Appointment>> GetAppointmentsByPatientId(int patientId);
        public Task<List<Appointment>> GetByDoctorAndDateAsync(int doctorId, DateOnly date);
        public Task UpdateStatus(int appointmentId, AppoinmentStatus newStatus);
        public Task Create(Appointment appointment);
        public void Delete(Appointment appointment);
        public void Update(Appointment appointment);
    }
}
