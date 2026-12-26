namespace ClinicApi.DTOs.Patients
{
    public class UpdatePatientDto
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int Age { get; set; }
    }
}
