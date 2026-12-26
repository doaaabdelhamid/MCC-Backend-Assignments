using ClinicApi.DTOs.Specialties;
using ClinicApi.Repositories.SpecialtyRepo;
using ClinicApi.Models;
namespace ClinicApi.Services
{
    public class SpecialtyService : ISpecialtyService
    {
        private readonly ISpecialtyRepository _specialtyRepository;

        public SpecialtyService(ISpecialtyRepository specialtyRepository)
        {
            _specialtyRepository = specialtyRepository;
        }

        public async Task<SpecialtyDto?> CreateAsync(CreateSpecialtyDto dto)
        {
            var specialty = new Specialty
            {
                Name = dto.Name
            };
            await _specialtyRepository.AddAsync(specialty);
            return ToDto(specialty);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var specialty = await _specialtyRepository.GetByIdAsync(id);
            if (specialty is null) return false;

            await _specialtyRepository.DeleteAsync(id);
            return true;
        }

        public async Task<IEnumerable<SpecialtyDto>> GetAllAsync()
        {
            var specialties = await _specialtyRepository.GetAllAsync();
            return specialties.Select(ToDto);
        }

        public async Task<SpecialtyDto?> GetByIdAsync(int id)
        {
            var specialty = await _specialtyRepository.GetByIdAsync(id);
            return specialty is null ? null : ToDto(specialty);
        }

        public async Task<bool> UpdateAsync(int id, UpdateSpecialtyDto dto)
        {
            var specialty = await _specialtyRepository.GetByIdAsync(id);
            if (specialty is null) return false;

            specialty.Name = dto.Name;
            await _specialtyRepository.UpdateAsync(specialty);
            return true;
        }

        private static SpecialtyDto ToDto(Specialty s) => new SpecialtyDto
        {
            Id = s.Id,
            Name = s.Name
        };
    }
}
