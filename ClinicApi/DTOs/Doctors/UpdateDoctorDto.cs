namespace ClinicApi.DTOs.Doctors
{
    public class UpdateDoctorDto
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int SpecialtyId { get; set; }
    }
}
