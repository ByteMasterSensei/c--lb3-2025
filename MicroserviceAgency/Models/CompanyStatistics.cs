using System.Text.Json.Serialization;

namespace MicroserviceAgency.Models;

public class CompanyStatistics
{
    [JsonPropertyName("companyName")]
    public string CompanyName { get; set; } = string.Empty;

    [JsonPropertyName("totalVacancies")]
    public int TotalVacancies { get; set; }

    [JsonPropertyName("averageSalary")]
    public decimal AverageSalary { get; set; }
}

