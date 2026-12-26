using ClinicApi.DTOs.Specialties;
using ClinicApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialtyController : ControllerBase
    {
        private readonly ISpecialtyService _specialtyService;

        public SpecialtyController(ISpecialtyService specialtyService)
        {
            _specialtyService = specialtyService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SpecialtyDto>>> GetAll()
        => Ok(await _specialtyService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<SpecialtyDto>> GetById(int id)
        {
            var specialty = await _specialtyService.GetByIdAsync(id);
            return specialty is null ? NotFound() : Ok(specialty);
        }

        [HttpPost]
        public async Task<ActionResult<SpecialtyDto>> Create(CreateSpecialtyDto dto)
        {
            var result = await _specialtyService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result!.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UpdateSpecialtyDto dto)
        => await _specialtyService.UpdateAsync(id, dto) ? NoContent() : NotFound();

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        => await _specialtyService.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
