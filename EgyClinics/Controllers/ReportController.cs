using EgyClinics.Data;
using EgyClinics.Dto;
using EgyClinics.Interface;
using EgyClinics.Models;
using EgyClinics.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EgyClinics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize("Doctor")]
    public class ReportController : ControllerBase
    {
        private readonly IReportRepository _reportRepo;
        private readonly UnitOFWork unitOFWork;

        public ReportController(UnitOFWork unitOFWork)
        {
            this.unitOFWork = unitOFWork;
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateReportDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = await unitOFWork.DoctorRepo.GetDoctorByUserId(userId);
            if (doctor == null)
            {
                return BadRequest("Doctor not found");
            }
            var patient = await unitOFWork.PatientRepo.GetbyId(dto.PatientId);
            if (patient == null)
            {
                return NotFound("Patient not found");
            }
            var report = new Report
            {
                Description = dto.Description,
                DoctorId = doctor.Id,
                PatientId = patient.Id,
                CreatedAt = DateTime.UtcNow
            };
            await _reportRepo.Create(report);
            unitOFWork.Save();
            return Ok("Report created successfully");
        }
        [HttpGet("MyReports")]
        public async Task<IActionResult> GetMyReports()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = await unitOFWork.DoctorRepo.GetDoctorByUserId(userId);
            if (doctor == null)
            {
                return BadRequest("Doctor not found");
            }
            var reports = await _reportRepo.GetByDoctorId(doctor.Id);
            var result = reports.Select(r => new
            {
                r.Id,
                r.Description,
                r.CreatedAt,
                PatientName = $"{r.Patient?.FName} {r.Patient?.LName}"
            });
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateReportDto dto)
        {
            var report = await _reportRepo.GetById(id);
            if (report == null)
            {
                return NotFound("Report not found");
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = await unitOFWork.DoctorRepo.GetDoctorByUserId(userId);
            if (doctor == null || report.DoctorId != doctor.Id)
            {
                return Unauthorized("You can't edit this report");
            }
            report.Description = dto.Description;
            await _reportRepo.Update(report);
            unitOFWork.Save();
            return Ok("Report updated successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var report = await _reportRepo.GetById(id);
            if (report == null)
            {
                return NotFound("Report not found");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = await unitOFWork.DoctorRepo.GetDoctorByUserId(userId);
            if (doctor == null || report.DoctorId != doctor.Id)
            {
                return Unauthorized("You can't delete this report");
            }
            await _reportRepo.Delete(report);
            unitOFWork.Save();
            return Ok("Report deleted successfully");
        }
    }
}
