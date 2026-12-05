using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_API_2.Data;
using Web_API_2.Domain;

namespace Web_API_2.Controllers
{
    [ApiController]
    [Route("api/Doctor")]
    public class DoctorController : ControllerBase
    {
        private readonly ApplicationDBcontext _context;

        public DoctorController(ApplicationDBcontext context)
        {
            _context = context;
        }

        [HttpGet("GetDoctors")]
        public async Task<IActionResult> GetDoctors()
        {
            var result = await _context.Doctors.ToListAsync();

            if (!result.Any())
                return NotFound();

            return Ok(result);
        }

        [HttpGet("GetDoctor/{id}")]
        public async Task<IActionResult> GetDoctorById(int id)
        {
            if (id <= 0)
                return BadRequest();

            var doctor = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == id);

            if (doctor == null)
                return NotFound();

            return Ok(doctor);
        }

        [HttpPost("Create-Doctor")]
        public async Task<IActionResult> CreateDoctor(string fullName, string specialty, string phone, string? email, decimal consultationFee)
        {
            var doctor = new Doctor()
            {
                FullName = fullName,
                Specialty = specialty,
                Phone = phone,
                Email = email,
                ConsultationFee = consultationFee
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDoctorById), new { id = doctor.Id }, doctor);
        }

        [HttpPut("Update-Doctor/{id}")]
        public async Task<IActionResult> UpdateDoctor(int id, string fullName, string specialty, string phone, string? email, decimal consultationFee)
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == id);

            if (doctor == null)
                return NotFound();

            doctor.FullName = fullName;
            doctor.Specialty = specialty;
            doctor.Phone = phone;
            doctor.Email = email;
            doctor.ConsultationFee = consultationFee;

            await _context.SaveChangesAsync();

            return Ok(doctor);
        }

        [HttpDelete("Delete-Doctor/{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == id);

            if (doctor == null)
                return NotFound();

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
