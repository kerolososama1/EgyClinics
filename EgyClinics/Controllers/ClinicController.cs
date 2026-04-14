using EgyClinics.Dto;
using EgyClinics.Interface;
using EgyClinics.Models;
using EgyClinics.Repository;
using EgyClinics.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EgyClinics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin")]
    public class ClinicController : ControllerBase
    {
        private readonly UnitOFWork unitOFWork;

        public ClinicController(UnitOFWork unitOFWork)
        {
            this.unitOFWork = unitOFWork;
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateClinicDto clinicDto)
        {
            var clinic = new Clinic
            {
                Name = clinicDto.Name,
                Phone = clinicDto.Phone,
                Address = clinicDto.Address,
            };
            await unitOFWork.ClinicRepo.Create(clinic);
            await unitOFWork.Save();
            return Ok("Clinic Created Successfully");
        }
        [HttpGet("GetAll")]
        [AllowAnonymous]
        public async Task<IActionResult> ViewAllClinics()
        {
            var clinics = await unitOFWork.ClinicRepo.ViewAllClinics();
            if (!clinics.Any())
            {
                return NotFound("No clinics found");
            }
            var result = clinics.Select(c => new ClinicDto
            {
                Id= c.Id,
                Name = c.Name,
                Phone = c.Phone,
                Address = c.Address,
                CreatedAt = c.CreatedAt
            });
            return Ok(result);
        }
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetClinicById(int id)
        {
            var clinic =await unitOFWork.ClinicRepo.GetById(id);
            if(clinic == null)
            {
                return NotFound("Not Clinic Found"); 
            }
            return Ok(new ClinicDto
            {
                Id=clinic.Id,
                Name=clinic.Name,
                Phone=clinic.Phone,
                Address=clinic.Address,
                CreatedAt=clinic.CreatedAt
            });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var clinic = await unitOFWork.ClinicRepo.GetById(id);
            if(clinic == null)
            {
                return NotFound("Not Clinic Found");
            }
            unitOFWork.ClinicRepo.Remove(clinic);
            await unitOFWork.Save();
            return Ok("Clinic removed successfully");
        }
        [HttpPut]
        public async Task<IActionResult> Update(ClinicDto clinicDto)
        {
            var Dbclinic = await unitOFWork.ClinicRepo.GetById(clinicDto.Id);
            if (Dbclinic == null)
            {
                return NotFound("Clinic Not Found");
            }
            Dbclinic.Name=clinicDto.Name;
            Dbclinic.Phone=clinicDto.Phone;
            Dbclinic.Address=clinicDto.Address;
             unitOFWork.ClinicRepo.Update(Dbclinic);
            await unitOFWork.Save();
            return Ok("clinic updated sucessfuly");
        }
    }
}
