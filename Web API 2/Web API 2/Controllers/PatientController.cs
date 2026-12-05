using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_API_2.Data;
using Web_API_2.Domain;

namespace Web_API_2.Controllers
{
    [ApiController]
    [Route("api/Patient")]
    public class PatientController : ControllerBase
    {
        private readonly ApplicationDBcontext _context;

        public PatientController(ApplicationDBcontext context)
        {
            _context = context;
        }

        [HttpGet("GetPatients")]
        public async Task<IActionResult> GetPatients()
        {
            var result = await _context.Patients.ToListAsync();

            if (!result.Any())
                return NotFound();

            return Ok(result);
        }

        [HttpGet("GetPatient/{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            if (id <= 0)
                return BadRequest();

            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == id);

            if (patient == null)
                return NotFound();

            return Ok(patient);
        }

        [HttpPost("Create-Patient")]
        public async Task<IActionResult> CreatePatient(string fullName, DateTime dateOfBirth, string gender, string phone, string? email, string? address)
        {
            var patient = new Patient()
            {
                FullName = fullName,
                DateOfBirth = dateOfBirth,
                Gender = gender,
                Phone = phone,
                Email = email,
                Address = address
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPatientById), new { id = patient.Id }, patient);
        }

        [HttpPut("Update-Patient/{id}")]
        public async Task<IActionResult> UpdatePatient(int id, string fullName, DateTime dateOfBirth, string gender, string phone, string? email, string? address)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == id);

            if (patient == null)
                return NotFound();

            patient.FullName = fullName;
            patient.DateOfBirth = dateOfBirth;
            patient.Gender = gender;
            patient.Phone = phone;
            patient.Email = email;
            patient.Address = address;

            await _context.SaveChangesAsync();

            return Ok(patient);
        }

        [HttpDelete("Delete-Patient/{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == id);

            if (patient == null)
                return NotFound();

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}