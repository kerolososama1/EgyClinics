using EgyClinics.Enums;

namespace EgyClinics.Dto
{
    public class PaymentInfoDto
    {
            public int Id { get; set; }
            public decimal Amount { get; set; }
            public PaymentStatus Status { get; set; }
            public PaymentMethod PaymentMethods { get; set; }

    }
}
