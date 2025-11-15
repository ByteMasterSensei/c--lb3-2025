using System.Text.Json.Serialization;

namespace MicroserviceAgency.Models;

public class Employer
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("companyName")]
    public string CompanyName { get; set; } = string.Empty;

    [JsonPropertyName("contactPerson")]
    public string ContactPerson { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }
}

