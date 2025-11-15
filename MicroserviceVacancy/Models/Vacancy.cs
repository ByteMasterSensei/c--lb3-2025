using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MicroserviceVacancy.Models;

[Table("Vacancies")]
public class Vacancy
{
    [Column("Id")]
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [Column("Position")]
    [JsonPropertyName("position")]
    public string Position { get; set; } = string.Empty;

    [Column("CompanyName")]
    [JsonPropertyName("companyName")]
    public string CompanyName { get; set; } = string.Empty;

    [Column("Salary", TypeName = "DECIMAL(10,2)")]
    [JsonPropertyName("salary")]
    public decimal? Salary { get; set; }

    [Column("Requirements")]
    [JsonPropertyName("requirements")]
    public string? Requirements { get; set; }

    [Column("EmployerId")]
    [JsonPropertyName("employerId")]
    public long EmployerId { get; set; }
}

