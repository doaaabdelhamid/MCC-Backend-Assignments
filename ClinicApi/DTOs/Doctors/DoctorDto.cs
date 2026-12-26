namespace ClinicApi.DTOs.Doctors
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int SpecialtyId { get; set; }
        public string? SpecialtyName { get; set; }
    }
}
