namespace Web_API_2.Domain
{
    public class Doctor
    {
        public int Id { get; set; } 

        public string FullName { get; set; } = string.Empty;

        public string Specialty { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string? Email { get; set; }

        public decimal ConsultationFee { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
