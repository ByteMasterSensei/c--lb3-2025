using System.Text.Json.Serialization;

namespace MicroserviceAgency.Models;

public class VacancyInfo
{
    [JsonPropertyName("position")]
    public string Position { get; set; } = string.Empty;

    [JsonPropertyName("companyName")]
    public string CompanyName { get; set; } = string.Empty;

    [JsonPropertyName("salary")]
    public decimal? Salary { get; set; }

    [JsonPropertyName("contactPerson")]
    public string ContactPerson { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }
}

