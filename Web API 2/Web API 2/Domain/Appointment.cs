namespace Web_API_2.Domain
{
    public class Appointment
    {
        public int Id { get; set; } 

        public DateTime AppointmentDate { get; set; }

        public string? Reason { get; set; }

        public string? Notes { get; set; }

        public AppointmentStatus Status { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public Patient? Patient { get; set; }

        public Doctor? Doctor { get; set; }
    }
}
