using EgyClinics.Models;

namespace EgyClinics.Interface
{
    public interface IPaymentRepository
    {
        public Task<Payment?> GetById(int id);
        public Task<Payment?> GetByAppointmentId(int appointmentId);
        public Task Create(Payment payment);
        public void Update(Payment payment);
    }
}
