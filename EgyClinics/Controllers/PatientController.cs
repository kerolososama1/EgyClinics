using EgyClinics.Dto;
using EgyClinics.Interface;
using EgyClinics.Models;
using EgyClinics.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EgyClinics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly UnitOFWork unitOFWork;
        private readonly UserManager<ApplicationUser> userManager;

        public PatientController(UnitOFWork unitOFWork, UserManager<ApplicationUser> userManager)
        {
            this.unitOFWork = unitOFWork;
            this.userManager = userManager;
        }

        [HttpGet("GetAll")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await unitOFWork.PatientRepo.GetAllPatient();
            if (!patients.Any())
            {
                return NotFound("No clinics found");
            }
            var result = patients.Select(c => new PatientDto
            {
                Id=c.Id,
                FName = c.FName,
                LName = c.LName,
                Phone = c.Phone,
                DateOfBirth = c.DateOfBirth,
                Gender = c.Gender
            });
            return Ok(result);
        }
        [HttpGet("Profile")]
        [Authorize("Patient")]
        public async Task<IActionResult> ShowProfile()
        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return BadRequest();
            }
            var patient = await unitOFWork.PatientRepo.GetPatientById(userId);
            if (patient == null)
            {
                return BadRequest("No Patient Found");
            }
            return Ok(new PatientDto
            {
                Id=patient.Id,
                FName=patient.FName,
                LName=patient.LName,
                Phone=patient.Phone,
                DateOfBirth=patient.DateOfBirth,
                Gender=patient.Gender,

            });
        }
        [HttpPut("Update")]
        [Authorize("Patient")]
        public async Task<IActionResult> updateProfile(PatientDto patientDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User not authenticated");
            }
            var patientDb = await unitOFWork.PatientRepo.GetPatientById(userId);
            if (patientDb == null)
            {
                return BadRequest("No Patient Found");
            }
            patientDb.FName=patientDto.FName;
            patientDb.LName=patientDto.LName;
            patientDb.Phone=patientDto.Phone;
            patientDb.DateOfBirth=patientDto.DateOfBirth;
            patientDb.Gender=patientDto.Gender;
             unitOFWork.PatientRepo.Update(patientDb);
            await unitOFWork.Save();
            return Ok("Profile Updated Successfully");
        }
    }
}
