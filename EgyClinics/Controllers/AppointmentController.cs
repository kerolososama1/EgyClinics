using EgyClinics.Dto;
using EgyClinics.Enums;
using EgyClinics.Interface;
using EgyClinics.Models;
using EgyClinics.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Claims;

namespace EgyClinics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentController : ControllerBase
    {
        private readonly UnitOFWork unitOfWork;

        public AppointmentController(UnitOFWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        [HttpPost("Create")]
        [Authorize(Roles ="Patient")]
        public async Task<IActionResult> CreateAppointment(CreateAppointmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var patient= await unitOfWork.PatientRepo.GetPatientById(userId);
            var available = await unitOfWork.DoctorWorkingHoursRepo
                .IsDoctorAvailable(dto.DoctorId, dto.AppointmentDate, dto.AppointmentTime);
            if (!available)
            {
                return BadRequest("Doctor is not available at this time");
            }
            var taken = await unitOfWork.DoctorWorkingHoursRepo
                .IsTimeTaken(dto.DoctorId, dto.AppointmentDate, dto.AppointmentTime);
            if (taken)
            {
                return BadRequest("This appointment time is already booked");
            }
            var past = unitOfWork.DoctorWorkingHoursRepo.IsTimeInThePast(dto.AppointmentDate, dto.AppointmentTime);
            if (past)
            {
                return BadRequest("Cannot book appointment in the past");
            }   
            var appointment = new Appointment
            {
                PatientId = patient.Id,
                DoctorId = dto.DoctorId,
                AppointmentDate = dto.AppointmentDate,
                AppointmentTime = dto.AppointmentTime,
                Notes = dto.Notes
            };
            await unitOfWork.AppointmentRepo.Create(appointment);
            await unitOfWork.Save();
            return Ok(new
            {
                appointment.Id,
                Message = "Appointment created successfully"
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await unitOfWork.AppointmentRepo.GetById(id);
            if (appointment == null)
            {
                return NotFound("Appointment not found");
            }
            return Ok(new AppointmentDto
            {
                Id =appointment.Id,
                Status = appointment.Status,
                AppointmentDate= appointment.AppointmentDate,
                AppointmentTime = appointment.AppointmentTime,
                Notes = appointment.Notes,
                CreatedAt = appointment.CreatedAt
            });
        }
        [HttpGet("Doctor-appointments")]
        [Authorize(Roles="Doctor")]
        public async Task<IActionResult> GetDoctorAppointments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("You must be logged in");
            }
            var doctor = await unitOfWork.DoctorRepo.GetDoctorByUserId(userId);
            if (doctor == null)
            {
                return NotFound("Doctor not found");
            }
            var myAppointments = await unitOfWork.AppointmentRepo.GetAppointmentsByDoctorId(doctor.Id);
            if (!myAppointments.Any())
            {
                return NotFound("You have no appointments");
            }
            var result = myAppointments.Select(a => new DoctorAppointmentDto
            {
                Id = a.Id,
                AppointmentDate = a.AppointmentDate,
                AppointmentTime = a.AppointmentTime,
                Status = a.Status,
                Patient = a.Payment != null ? new PatientDto
                {
                    Id = a.Patient.Id,
                    FName = a.Patient.FName,
                    LName = a.Patient.LName,
                    Phone = a.Patient.Phone,
                    Gender = a.Patient.Gender,
                    DateOfBirth = a.Patient.DateOfBirth
                } : null,
                Payment = a.Payment != null ? new PaymentInfoDto
                {
                    Id = a.Payment.Id,
                    Amount = a.Payment.Amount,
                    Status = a.Payment.Status,
                    PaymentMethods = a.Payment.PaymentMethods
                } : null
            }).ToList();
            return Ok(result);
        }
        [HttpGet("Patient-appointments")]
        [Authorize("Patient")]
        public async Task<IActionResult> GetPatientAppointments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("You must be logged in");
            }
            var patient = await unitOfWork.PatientRepo.GetPatientByUserId(userId);
            if (patient == null)
            {
                return NotFound("Patient not found");
            }
            var myAppointments = await unitOfWork.AppointmentRepo.GetAppointmentsByPatientId(patient.Id);
            if (!myAppointments.Any())
            {
                return NotFound("You have no appointments");
            }
            var result = myAppointments.Select(a => new PatientAppointmentDto
            {
                Id = a.Id,
                AppointmentDate = a.AppointmentDate,
                AppointmentTime = a.AppointmentTime,
                Status = a.Status,
                Doctor = a.Doctor != null ?new DoctorDto
                {
                    Id = a.Doctor.Id,
                    FName = a.Doctor.FName,
                    LName= a.Doctor.LName,
                    Specialization = a.Doctor.Specialization,
                    Phone = a.Doctor.Phone,
                    ClinicName = a.Doctor.Clinic.Name
                }:null,
                Payment = a.Payment != null ? new PaymentInfoDto
                {
                    Id = a.Payment.Id,
                    Amount = a.Payment.Amount,
                    Status = a.Payment.Status,
                    PaymentMethods = a.Payment.PaymentMethods
                } : null
            }).ToList();
            return Ok(result);
        }
            [HttpGet("by-doctor-and-date")]
            [Authorize(Roles = "Doctor,Admin")]
            public async Task<IActionResult> GetByDoctorAndDate(int doctorId, DateOnly date)
            {
                var doctor = await unitOfWork.DoctorRepo.GetById(doctorId);
                if (doctor == null)
                    return NotFound("Doctor not found");

                var appointments = await unitOfWork.AppointmentRepo
                    .GetByDoctorAndDateAsync(doctorId, date);

                var result = appointments.Select(a => new AppointmentDto
                {
                    Id=a.Id,
                    AppointmentDate= a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime,
                    Notes = a.Notes,
                    FName = a.Patient.FName,
                    LName=a.Patient.LName
                });

                return Ok(result);
            }

        [HttpDelete("{id}")]
        [Authorize(Roles ="Patient")]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await unitOfWork.AppointmentRepo.GetById(id);

            if (appointment == null)
            {
                return NotFound("Appointment not found");
            }

            unitOfWork.AppointmentRepo.Delete(appointment);
            await unitOfWork.Save();
            return Ok("Appointment deleted successfully");
        }

        [HttpPut]
        [Authorize("Patient")]
        public async Task<IActionResult> Update(UpdateAppointmentDto dto)
        {
            var appointment = await unitOfWork.AppointmentRepo.GetById(dto.Id);

            var available = await unitOfWork.DoctorWorkingHoursRepo
                .IsDoctorAvailable(dto.DoctorId, dto.AppointmentDate, dto.AppointmentTime);
            if (!available)
            {
                return BadRequest("Doctor is not available at this time");
            }
            var taken = await unitOfWork.DoctorWorkingHoursRepo
                .IsTimeTaken(dto.DoctorId, dto.AppointmentDate, dto.AppointmentTime);
            if (taken)
            {
                return BadRequest("This appointment time is already booked");
            }
            var past = unitOfWork.DoctorWorkingHoursRepo.IsTimeInThePast(dto.AppointmentDate, dto.AppointmentTime);
            if (past)
            {
                return BadRequest("Cannot book appointment in the past");
            }
            appointment.Id = dto.Id;
            appointment.AppointmentDate = dto.AppointmentDate;
            appointment.AppointmentTime = dto.AppointmentTime;
            appointment.Notes = dto.Notes;

            unitOfWork.AppointmentRepo.Update(appointment);
            await unitOfWork.Save();
            return Ok("Appointment updated successfully");
        }
        [HttpPut("{id}/status")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateAppointmentStatusDto dto)
        {   
            var appointment = await unitOfWork.AppointmentRepo.GetById(id);

            if (appointment == null)
            {
                return NotFound("Appointment not found");
            }
            appointment.Status = dto.Status;
            unitOfWork.AppointmentRepo.Update(appointment);
            await unitOfWork.Save();
            return Ok("Appointment status updated");
        }
    }
}
