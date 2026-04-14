using EgyClinics.Dto;
using EgyClinics.Enums;
using EgyClinics.Interface;
using EgyClinics.Models;
using EgyClinics.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EgyClinics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize("Patient")]
    public class PaymentController : ControllerBase
    {
        private readonly UnitOFWork unitOFWork;

        public PaymentController(UnitOFWork unitOFWork)
        {
           
            this.unitOFWork = unitOFWork;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreatePaymentDto dto)
        {
            var appointment = await unitOFWork.AppointmentRepo.GetById(dto.AppointmentId);

            if (appointment == null)
                return NotFound("Appointment not found");

            if (appointment.Status == AppoinmentStatus.Cancelled)
                return BadRequest("Cannot pay for cancelled appointment");

            var payment = new Payment
            {
                AppointmentId = dto.AppointmentId,
                Amount = dto.Amount,
                PaymentDate = DateTime.UtcNow,
                PaymentMethods = dto.PaymentMethod,
                Status = PaymentStatus.Pending
            };
            await unitOFWork.PaymentRepo.Create(payment);
            appointment.Status = AppoinmentStatus.Pending;
            appointment.Payment = payment;
            unitOFWork.AppointmentRepo.Update(appointment);
            await unitOFWork.Save();
            return Ok("Payment successful and appointment completed");
        }
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdatePaymentStatusDto dto)
        {
            var payment = await unitOFWork.PaymentRepo.GetById(id);
            if (payment == null)
                return NotFound("Payment not found");

            payment.Status = dto.Status;
            unitOFWork.PaymentRepo.Update(payment);
            await unitOFWork.Save();
            return Ok("Payment status updated");
        }
    }
}
