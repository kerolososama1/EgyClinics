using EgyClinics.Dto;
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
    public class DoctorController : ControllerBase
    {
        private readonly UnitOFWork unitOfWork;

        public DoctorController(UnitOFWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await unitOfWork.DoctorRepo.GetAll();

            var result = doctors.Select(d => new DoctorDto
            {
                Id = d.Id,
                FName = d.FName,
                LName = d.LName,
                Specialization = d.Specialization,
                ClinicName = d.Clinic.Name,
                Phone = d.Phone
            });

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await unitOfWork.DoctorRepo.GetById(id);
            if (doctor == null)
            {
                return NotFound("Doctor Not Found");
            }
            return Ok(new DoctorDto
            {
                Id = doctor.Id,
                FName = doctor.FName,
                LName = doctor.LName,
                Specialization = doctor.Specialization,
                ClinicName = doctor.Clinic.Name,
                Phone = doctor.Phone
            });
        }
        [HttpPut("{id}")]
        [Authorize(Roles ="Doctor")]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto)
        {
            var doctor = await unitOfWork.DoctorRepo.GetById(id);
            if (doctor == null)
            {
                return NotFound("Doctor Not Found");
            }
            doctor.FName = dto.FName;
            doctor.LName = dto.LName;
            doctor.Specialization = dto.Specialization;
            doctor.Phone = dto.Phone;
            doctor.ClinicId= dto.ClinicId;

            unitOfWork.DoctorRepo.Update(doctor);
            await unitOfWork.Save();  
            return Ok("Doctor updated successfully");
        }
    }
}
