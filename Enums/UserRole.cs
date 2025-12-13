using System.Text.Json.Serialization;

namespace kpi_icr_project.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum UserRole
    {
        User,
        Admin,
        Manager
    }
}
