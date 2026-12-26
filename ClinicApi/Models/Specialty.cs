using System.Numerics;

namespace ClinicApi.Models
{
    public class Specialty
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Doctor> Doctors { get; set; } = new();
    }
}
