using Microsoft.AspNetCore.Mvc;
using MicroserviceAgency.Models;
using MicroserviceAgency.Services;

namespace MicroserviceAgency.Controllers;

[ApiController]
[Route("api/agency")]
public class AgencyController : ControllerBase
{
    private readonly VacancyService _vacancyService;
    private readonly EmployerService _employerService;
    private readonly ILogger<AgencyController> _logger;

    public AgencyController(
        VacancyService vacancyService,
        EmployerService employerService,
        ILogger<AgencyController> logger)
    {
        _vacancyService = vacancyService;
        _employerService = employerService;
        _logger = logger;
    }

    [HttpGet("vacancies/{companyName}")]
    public async Task<ActionResult<List<Vacancy>>> GetVacanciesByCompany(string companyName)
    {
        try
        {
            var allVacancies = await _vacancyService.GetAllVacanciesAsync();
            var filteredVacancies = allVacancies
                .Where(v => v.CompanyName.Equals(companyName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(filteredVacancies);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting vacancies for company {CompanyName}", companyName);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("info/{vacancyId}")]
    public async Task<ActionResult<VacancyInfo>> GetVacancyInfo(long vacancyId)
    {
        try
        {
            var vacancy = await _vacancyService.GetVacancyByIdAsync(vacancyId);
            if (vacancy == null)
            {
                return NotFound($"Vacancy with id {vacancyId} not found");
            }

            var employer = await _employerService.GetEmployerByIdAsync(vacancy.EmployerId);
            if (employer == null)
            {
                return NotFound($"Employer with id {vacancy.EmployerId} not found");
            }

            var vacancyInfo = new VacancyInfo
            {
                Position = vacancy.Position,
                CompanyName = vacancy.CompanyName,
                Salary = vacancy.Salary,
                ContactPerson = employer.ContactPerson,
                Phone = employer.Phone
            };

            return Ok(vacancyInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting vacancy info for {VacancyId}", vacancyId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("statistics/{employerId}")]
    public async Task<ActionResult<CompanyStatistics>> GetStatistics(long employerId)
    {
        try
        {
            var employer = await _employerService.GetEmployerByIdAsync(employerId);
            if (employer == null)
            {
                return NotFound($"Employer with id {employerId} not found");
            }

            var allVacancies = await _vacancyService.GetAllVacanciesAsync();
            var employerVacancies = allVacancies
                .Where(v => v.EmployerId == employerId)
                .ToList();

            var totalVacancies = employerVacancies.Count;
            var averageSalary = employerVacancies
                .Where(v => v.Salary.HasValue)
                .Select(v => v.Salary!.Value)
                .DefaultIfEmpty(0)
                .Average();

            var statistics = new CompanyStatistics
            {
                CompanyName = employer.CompanyName,
                TotalVacancies = totalVacancies,
                AverageSalary = averageSalary
            };

            return Ok(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting statistics for employer {EmployerId}", employerId);
            return StatusCode(500, "Internal server error");
        }
    }
}

