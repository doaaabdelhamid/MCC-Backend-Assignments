using ClinicApi.DTOs.Appointments;
using ClinicApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll()
        => Ok(await _appointmentService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentDto>> GetById(int id)
        {
            var appointment = await _appointmentService.GetByIdAsync(id);
            return appointment is null ? NotFound() : Ok(appointment);
        }

        [HttpPost]
        public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentDto dto)
        {
            var result = await _appointmentService.CreateAsync(dto);
            if (result is null) return BadRequest("Doctor or Patient not found");

            return CreatedAtAction(nameof(GetById), new { id = result!.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UpdateAppointmentDto dto)
        => await _appointmentService.UpdateAsync(id, dto) ? NoContent() : NotFound("Appointment, Doctor or Patient not found");

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        => await _appointmentService.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
