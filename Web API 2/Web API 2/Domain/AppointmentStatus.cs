using System.Text.Json.Serialization;
namespace Web_API_2.Domain
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AppointmentStatus
    {
        Scheduled,
        Completed,
        Cancelled
    }
}
