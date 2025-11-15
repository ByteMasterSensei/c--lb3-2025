using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MicroserviceEmployer.Models;

[Table("Employers")]
public class Employer
{
    [Column("Id")]
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [Column("CompanyName")]
    [JsonPropertyName("companyName")]
    public string CompanyName { get; set; } = string.Empty;

    [Column("ContactPerson")]
    [JsonPropertyName("contactPerson")]
    public string ContactPerson { get; set; } = string.Empty;

    [Column("Phone")]
    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [Column("Email")]
    [JsonPropertyName("email")]
    public string? Email { get; set; }
}

