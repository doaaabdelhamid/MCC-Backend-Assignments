using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_API_2.Data;
using Web_API_2.Domain;

namespace Web_API_2.Controllers
{
    [ApiController]
    [Route("api/Appointment")]
    public class AppointmentController : ControllerBase
    {
        private readonly ApplicationDBcontext _context;

        public AppointmentController(ApplicationDBcontext context)
        {
            _context = context;
        }

        [HttpGet("GetAppointments")]
        public async Task<IActionResult> GetAppointments()
        {
            var result = await _context.Appointments.ToListAsync();

            if (!result.Any())
                return NotFound();

            return Ok(result);
        }

        [HttpGet("GetAppointment/{id}")]
        public async Task<IActionResult> GetAppointmentById(int id)
        {
            if (id <= 0)
                return BadRequest();

            var appointment = await _context.Appointments.FirstOrDefaultAsync(x => x.Id == id);

            if (appointment == null)
                return NotFound();

            return Ok(appointment);
        }

        [HttpPost("Create-Appointment")]
        public async Task<IActionResult> CreateAppointment(DateTime appointmentDate, string? reason, string? notes, AppointmentStatus status, int patientId, int doctorId)
        {
            // The patient and the doctor must exist
            if (!await _context.Patients.AnyAsync(p => p.Id == patientId))
                return BadRequest("Patient not found");

            if (!await _context.Doctors.AnyAsync(d => d.Id == doctorId))
                return BadRequest("Doctor not found");

            var appointment = new Appointment()
            {
                AppointmentDate = appointmentDate,
                Reason = reason,
                Notes = notes,
                Status = status,
                PatientId = patientId,
                DoctorId = doctorId
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAppointmentById), new { id = appointment.Id }, appointment);
        }

        [HttpPut("Update-Appointment/{id}")]
        public async Task<IActionResult> UpdateAppointment(int id, DateTime appointmentDate, string? reason, string? notes, AppointmentStatus status, int patientId, int doctorId)
        {
            var appointment = await _context.Appointments.FirstOrDefaultAsync(x => x.Id == id);

            if (appointment == null)
                return NotFound();

            // The patient and the doctor must exist
            if (!await _context.Patients.AnyAsync(p => p.Id == patientId))
                return BadRequest("Patient not found");

            if (!await _context.Doctors.AnyAsync(d => d.Id == doctorId))
                return BadRequest("Doctor not found");

            appointment.AppointmentDate = appointmentDate;
            appointment.Reason = reason;
            appointment.Notes = notes;
            appointment.Status = status;
            appointment.PatientId = patientId;
            appointment.DoctorId = doctorId;

            await _context.SaveChangesAsync();

            return Ok(appointment);
        }

        [HttpDelete("Delete-Appointment/{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var appointment = await _context.Appointments.FirstOrDefaultAsync(x => x.Id == id);

            if (appointment == null)
                return NotFound();

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
