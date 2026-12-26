using ClinicApi.DTOs.Appointments;
using ClinicApi.Repositories.AppointmentRepo;
using ClinicApi.Repositories.DoctorRepo;
using ClinicApi.Repositories.PatientRepo;
using ClinicApi.Models;

namespace ClinicApi.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IPatientRepository _patientRepository;

        public AppointmentService(
            IAppointmentRepository appointmentRepository,
            IDoctorRepository doctorRepository,
            IPatientRepository patientRepository)
        {
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
        }

        // returns null if the doctor or the patient does not exist
        public async Task<AppointmentDto?> CreateAsync(CreateAppointmentDto dto)
        {
            if (await _doctorRepository.GetByIdAsync(dto.DoctorId) is null) return null;
            if (await _patientRepository.GetByIdAsync(dto.PatientId) is null) return null;

            var appointment = new Appointment
            {
                Date = dto.Date,
                DoctorId = dto.DoctorId,
                PatientId = dto.PatientId
            };
            await _appointmentRepository.AddAsync(appointment);

            var created = await _appointmentRepository.GetByIdAsync(appointment.Id);
            return ToDto(created!);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment is null) return false;

            await _appointmentRepository.DeleteAsync(id);
            return true;
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllAsync()
        {
            var appointments = await _appointmentRepository.GetAllAsync();
            return appointments.Select(ToDto);
        }

        public async Task<AppointmentDto?> GetByIdAsync(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            return appointment is null ? null : ToDto(appointment);
        }

        // returns false if the appointment, the doctor or the patient does not exist
        public async Task<bool> UpdateAsync(int id, UpdateAppointmentDto dto)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment is null) return false;

            if (await _doctorRepository.GetByIdAsync(dto.DoctorId) is null) return false;
            if (await _patientRepository.GetByIdAsync(dto.PatientId) is null) return false;

            appointment.Date = dto.Date;
            appointment.DoctorId = dto.DoctorId;
            appointment.PatientId = dto.PatientId;
            appointment.Doctor = null!;
            appointment.Patient = null!;

            await _appointmentRepository.UpdateAsync(appointment);
            return true;
        }

        private static AppointmentDto ToDto(Appointment a) => new AppointmentDto
        {
            Id = a.Id,
            Date = a.Date,
            DoctorId = a.DoctorId,
            DoctorName = a.Doctor?.Name,
            PatientId = a.PatientId,
            PatientName = a.Patient?.Name
        };
    }
}
