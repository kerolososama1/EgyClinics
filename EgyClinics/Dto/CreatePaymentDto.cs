using EgyClinics.Enums;

namespace EgyClinics.Dto
{
    public class CreatePaymentDto
    {
        public int AppointmentId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }

    }
}
