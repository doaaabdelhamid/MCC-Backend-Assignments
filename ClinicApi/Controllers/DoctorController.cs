using ClinicApi.DTOs.Doctors;
using ClinicApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll()
        => Ok(await _doctorService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorDto>> GetById(int id)
        {
            var doctor = await _doctorService.GetByIdAsync(id);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto)
        {
            var result = await _doctorService.CreateAsync(dto);
            if (result is null) return BadRequest("Specialty not found");

            return CreatedAtAction(nameof(GetById), new { id = result!.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UpdateDoctorDto dto)
        => await _doctorService.UpdateAsync(id, dto) ? NoContent() : NotFound("Doctor or Specialty not found");

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        => await _doctorService.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
