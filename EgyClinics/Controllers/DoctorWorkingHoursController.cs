using EgyClinics.Dto;
using EgyClinics.Interface;
using EgyClinics.Models;
using EgyClinics.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EgyClinics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorWorkingHoursController : ControllerBase
    {
        private readonly UnitOFWork unitOFWork;

        public DoctorWorkingHoursController(UnitOFWork unitOFWork)
        {
            this.unitOFWork = unitOFWork;
        }
        [HttpPost("{doctorId}/AddWorkingHours")]
        [Authorize(Roles ="Doctor")]
        public async Task<IActionResult> AddWorkingHours(int doctorId, CreateDoctorWorkingHoursDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = await unitOFWork.DoctorRepo.GetById(doctorId);
            if (doctor == null)
            {
                return NotFound("Doctor not found");
            }
            var workingHours = new DoctorWorkingHours
            {
                DoctorId =doctor.Id,
                DaysOfWeek = dto.DaysOfWeek,
                Start = dto.Start,
                End = dto.End
            };
            await unitOFWork.DoctorWorkingHoursRepo.Create(workingHours);
            await unitOFWork.Save();
            return Ok("Working hours created successfully");
        }
        [HttpGet("{doctorId}/doctor")]
        public async Task<IActionResult> GetByDoctor(int doctorId)
        {
            var workinghours = await unitOFWork.DoctorWorkingHoursRepo.GetByDoctorId(doctorId);
            var result = workinghours.Select(w=>new DoctorWorkingHoursDto
            {
                Id=w.Id,
                DaysOfWeek=w.DaysOfWeek,
                Start=w.Start,
                End=w.End
            });
            return Ok(result);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return BadRequest("you should login");
            }
            var doctor = await unitOFWork.DoctorRepo.GetDoctorByUserId(userId);
            if (doctor == null)
            {
                return BadRequest("doctor not found");
            }
            var doctorId = doctor.Id;

            var hours = await unitOFWork.DoctorWorkingHoursRepo.GetByIdAndDoctorId(id, doctorId);

            if (hours == null)
                return NotFound();

            unitOFWork.DoctorWorkingHoursRepo.Delete(hours);
            await unitOFWork.Save();
            return Ok("Working hours deleted successfully");
        }
    }
}
