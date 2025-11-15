using System.Text.Json;
using MicroserviceAgency.Models;

namespace MicroserviceAgency.Services;

public class VacancyService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<VacancyService> _logger;

    public VacancyService(HttpClient httpClient, ILogger<VacancyService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<Vacancy>> GetAllVacanciesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/vacancies");
            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();
            var content = System.Text.Encoding.UTF8.GetString(bytes);
            var vacancies = JsonSerializer.Deserialize<List<Vacancy>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            return vacancies ?? new List<Vacancy>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching vacancies");
            throw;
        }
    }

    public async Task<Vacancy?> GetVacancyByIdAsync(long id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/vacancies/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();
            var content = System.Text.Encoding.UTF8.GetString(bytes);
            var vacancy = JsonSerializer.Deserialize<Vacancy>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            return vacancy;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching vacancy {Id}", id);
            throw;
        }
    }
}

