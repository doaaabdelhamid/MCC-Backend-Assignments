using ClinicApi.DTOs.Specialties;

namespace ClinicApi.Services
{
    public interface ISpecialtyService
    {
        Task<IEnumerable<SpecialtyDto>> GetAllAsync();

        Task<SpecialtyDto?> GetByIdAsync(int id);

        Task<SpecialtyDto?> CreateAsync(CreateSpecialtyDto dto);

        Task<bool> UpdateAsync(int id, UpdateSpecialtyDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
