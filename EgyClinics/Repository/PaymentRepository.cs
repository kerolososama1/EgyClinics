using EgyClinics.Data;
using EgyClinics.Interface;
using EgyClinics.Models;
using Microsoft.EntityFrameworkCore;

namespace EgyClinics.Repository
{
    public class PaymentRepository:IPaymentRepository
    {
        private readonly EgyClinicsDbContext context;

        public PaymentRepository(EgyClinicsDbContext context)
        {
            this.context = context;
        }

        public async Task<Payment?> GetById(int id)
        {
            return await context.Payments
                .Include(p => p.Appointment)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Payment?> GetByAppointmentId(int appointmentId)
        {
            return await context.Payments
                .FirstOrDefaultAsync(p => p.AppointmentId == appointmentId);
        }

        public async Task Create(Payment payment)
        {
            await context.Payments.AddAsync(payment);
        }

        public async Task Update(Payment payment)
        {
            context.Payments.Update(payment);
        }
    }
}
