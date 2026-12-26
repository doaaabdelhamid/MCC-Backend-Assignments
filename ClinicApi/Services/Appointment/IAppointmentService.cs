using ClinicApi.DTOs.Appointments;

namespace ClinicApi.Services
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetAllAsync();

        Task<AppointmentDto?> GetByIdAsync(int id);

        Task<AppointmentDto?> CreateAsync(CreateAppointmentDto dto);

        Task<bool> UpdateAsync(int id, UpdateAppointmentDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
