using System.Text.Json.Serialization;

namespace MicroserviceAgency.Models;

public class Vacancy
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("position")]
    public string Position { get; set; } = string.Empty;

    [JsonPropertyName("companyName")]
    public string CompanyName { get; set; } = string.Empty;

    [JsonPropertyName("salary")]
    public decimal? Salary { get; set; }

    [JsonPropertyName("requirements")]
    public string? Requirements { get; set; }

    [JsonPropertyName("employerId")]
    public long EmployerId { get; set; }
}

