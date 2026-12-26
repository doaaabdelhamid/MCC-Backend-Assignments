using ClinicApi.DTOs.Patients;
using ClinicApi.Repositories.PatientRepo;
using ClinicApi.Models;

namespace ClinicApi.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<PatientDto?> CreateAsync(CreatePatientDto dto)
        {
            var patient = new Patient
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Age = dto.Age
            };
            await _patientRepository.AddAsync(patient);
            return ToDto(patient);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient is null) return false;

            await _patientRepository.DeleteAsync(id);
            return true;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync()
        {
            var patients = await _patientRepository.GetAllAsync();
            return patients.Select(ToDto);
        }

        public async Task<PatientDto?> GetByIdAsync(int id)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            return patient is null ? null : ToDto(patient);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient is null) return false;

            patient.Name = dto.Name;
            patient.Phone = dto.Phone;
            patient.Age = dto.Age;
            await _patientRepository.UpdateAsync(patient);
            return true;
        }

        private static PatientDto ToDto(Patient p) => new PatientDto
        {
            Id = p.Id,
            Name = p.Name,
            Phone = p.Phone,
            Age = p.Age
        };
    }
}
