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
  
    public class DoctorDayOffController : ControllerBase
    {
        private readonly UnitOFWork unitOFWork;

        public DoctorDayOffController(UnitOFWork unitOFWork)
        {
            this.unitOFWork = unitOFWork;
        }
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> AddDayOff(CreateDoctorDaysOffDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return BadRequest("you should login");
            }
            var doctor=await unitOFWork.DoctorRepo.GetDoctorByUserId(userId);
            if(doctor==null)
            {
                return BadRequest("doctor not found");
            }
            var doctorId=doctor.Id;
            if (await unitOFWork.DoctorDaysOffRepo.ExistsAsync(doctorId, dto.Date))
            {
                return BadRequest("You already added a day off for this date.");
            }
            
            var dayOff = new DoctorDayOff
            {
                DoctorId = doctorId,
                Date = dto.Date,
                Reason = dto.Reason
            };

            await unitOFWork.DoctorDaysOffRepo.AddAsync(dayOff);
            await unitOFWork.Save();
            return Ok("Day off added successfully.");
        }
        [HttpGet("{doctorId}")]
        public async Task<IActionResult> GetMyDaysOff(int doctorId)
        {
            var daysOff = await unitOFWork.DoctorDaysOffRepo.GetByDoctorIdAsync(doctorId);

            var result = daysOff.Select(d => new DoctorDaysOffDto
            {
                Id = d.Id,
                Date = d.Date,
                Reason = d.Reason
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

            var dayOff = await unitOFWork.DoctorDaysOffRepo.GetByIdAndDoctorIdAsync(id, doctorId);

            if (dayOff == null)
                return NotFound();

            unitOFWork.DoctorDaysOffRepo.Delete(dayOff);
            await unitOFWork.Save();
            return Ok("Day off deleted successfully.");
        }
    }

}
