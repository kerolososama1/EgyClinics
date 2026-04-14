using EgyClinics.Data;
using EgyClinics.Dto;
using EgyClinics.Models;
using EgyClinics.Utiltity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Web;

namespace EgyClinics.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly EgyClinicsDbContext dbContext;
        private readonly IEmailService emailService;
        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration, EgyClinicsDbContext dbContext, IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            this.dbContext = dbContext;
            this.emailService = emailService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                var user = new ApplicationUser
                {
                    UserName = dto.Email,
                    Email = dto.Email,
                    FName = dto.FName,
                    LName = dto.LName
                };
                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                {
                    return BadRequest(result.Errors);
                }
                var roleResult = await _userManager.AddToRoleAsync(user, "Patient");
                if (!roleResult.Succeeded)
                {
                    throw new Exception("Failed to assign role.");
                }
                dbContext.Patients.Add(new Patient
                {
                    FName = dto.FName,
                    LName = dto.LName,
                    Phone = dto.Phone,
                    Gender = dto.Gender,
                    DateOfBirth = dto.DateOfBirth,
                    UserId = user.Id
                });
                await dbContext.SaveChangesAsync();
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var link = $"{_configuration["App:ApiBaseUrl"]}/api/Account/confirm-email?userId={user.Id}&token={HttpUtility.UrlEncode(token)}";
                await emailService.SendAsync(user.Email, "Confirm your email",
                    $"<h4>Please confirm your account</h4><a href='{link}'>Confirm Email</a>");
                await transaction.CommitAsync();
                return Ok("Registered successfully. Confirmation email sent.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest($"Registration failed: {ex.Message}");
            }
        }
        [HttpPost("register-doctor")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> RegisterDoctor(RegisterDoctorDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var clinic = await dbContext.Clinics.FindAsync(dto.ClinicId);
            if (clinic == null)
            {
                return BadRequest("Clinic not found. Please provide a valid ClinicId.");
            }
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FName = dto.FName,
                LName = dto.LName,
                EmailConfirmed = false
            };
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            var roleResult = await _userManager.AddToRoleAsync(user, "Doctor");
            if (!roleResult.Succeeded)
            {
                return BadRequest(roleResult.Errors);
            }
            var doctor = new Doctor
            {
                FName = dto.FName,
                LName = dto.LName,
                Phone = dto.Phone,
                Specialization = dto.Specialization,
                ClinicId = dto.ClinicId,
                UserId = user.Id,
                Bio = dto.Bio ?? ""
            };
            dbContext.Doctors.Add(doctor);
            await dbContext.SaveChangesAsync();
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebUtility.UrlEncode(token);
            var confirmationLink = $"{_configuration["App:ApiBaseUrl"]}/api/Account/confirm-email" +
                                   $"?userId={user.Id}&token={encodedToken}";
            await emailService.SendAsync(
                user.Email,
                "Confirm your email",
                $@"<h4>Please confirm your email by clicking the link below:</h4>
           <a href='{confirmationLink}'>Confirm Email</a>");
            return Ok(new { message = "Doctor registered successfully. Please confirm your email." });
        }
        [HttpPost("Login")] 
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) 
            {
                return Unauthorized(); 
            }
            if (!user.EmailConfirmed)
            {
                return BadRequest("Confirm email first");
            }
            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
            {
                return Unauthorized();
            }
            var roles = await _userManager.GetRolesAsync(user); 
            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier,user.Id), 
                new Claim(ClaimTypes.Email,user.Email!),
                new Claim("FirstName", user.FName),
                new Claim("LastName", user.LName) 
            };
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims, expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: creds);
            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), expires = token.ValidTo });
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return BadRequest("Invalid user");


            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
                return BadRequest("Invalid or expired token");
            return Ok("Email confirmed successfully");
        }
        [HttpPost("forgot-password")]
        [Authorize]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !user.EmailConfirmed)
                return Ok("If email exists, reset link sent");
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var link =
            $"{_configuration["App:ApiBaseUrl"]}/api/Account/reset-password" +
            $"?email={user.Email}&token={HttpUtility.UrlEncode(token)}";
            await emailService.SendAsync(
            user.Email!,
            "Reset Password",
            $"<a href='{link}'>Reset Password</a>"
            );
            return Ok("Reset email sent");
        }
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Unauthorized();
            }
            var result = await _userManager.ChangePasswordAsync(
                user,
                dto.CurrentPassword,
                dto.NewPassword
            );

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok("Password changed successfully");
        }

    }
}
