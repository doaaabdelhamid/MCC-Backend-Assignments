namespace ClinicApi.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int SpecialtyId { get; set; }
        public Specialty Specialty { get; set; } = null!;
        public List<Appointment> Appointments { get; set; } = new();
    }
}
