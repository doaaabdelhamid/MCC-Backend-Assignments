using ClinicApi.DTOs.Doctors;
using ClinicApi.Repositories.DoctorRepo;
using ClinicApi.Repositories.SpecialtyRepo;
using ClinicApi.Models;

namespace ClinicApi.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly ISpecialtyRepository _specialtyRepository;

        public DoctorService(IDoctorRepository doctorRepository, ISpecialtyRepository specialtyRepository)
        {
            _doctorRepository = doctorRepository;
            _specialtyRepository = specialtyRepository;
        }

        // returns null if the specialty does not exist
        public async Task<DoctorDto?> CreateAsync(CreateDoctorDto dto)
        {
            var specialty = await _specialtyRepository.GetByIdAsync(dto.SpecialtyId);
            if (specialty is null) return null;

            var doctor = new Doctor
            {
                Name = dto.Name,
                Phone = dto.Phone,
                SpecialtyId = dto.SpecialtyId
            };
            await _doctorRepository.AddAsync(doctor);

            var created = await _doctorRepository.GetByIdAsync(doctor.Id);
            return ToDto(created!);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id);
            if (doctor is null) return false;

            await _doctorRepository.DeleteAsync(id);
            return true;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync()
        {
            var doctors = await _doctorRepository.GetAllAsync();
            return doctors.Select(ToDto);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id);
            return doctor is null ? null : ToDto(doctor);
        }

        // returns false if the doctor or the specialty does not exist
        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id);
            if (doctor is null) return false;

            var specialty = await _specialtyRepository.GetByIdAsync(dto.SpecialtyId);
            if (specialty is null) return false;

            doctor.Name = dto.Name;
            doctor.Phone = dto.Phone;
            doctor.SpecialtyId = dto.SpecialtyId;
            doctor.Specialty = null!;

            await _doctorRepository.UpdateAsync(doctor);
            return true;
        }

        private static DoctorDto ToDto(Doctor d) => new DoctorDto
        {
            Id = d.Id,
            Name = d.Name,
            Phone = d.Phone,
            SpecialtyId = d.SpecialtyId,
            SpecialtyName = d.Specialty?.Name
        };
    }
}
