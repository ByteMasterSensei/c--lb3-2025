using MicroserviceVacancy.Models;
using System.Collections.Generic;
using System.Linq;

namespace KadrovoeAgentstvo.Core.Services;

public class CompanyStatistics
{
    public string CompanyName { get; set; } = string.Empty;
    public int TotalVacancies { get; set; }
    public decimal AverageSalary { get; set; }
}

public class StatisticsService
{
    public CompanyStatistics GetCompanyStatistics(long employerId, List<Vacancy> vacancies)
    {
        if (vacancies == null)
            return new CompanyStatistics();

        var companyVacancies = vacancies
            .Where(v => v.EmployerId == employerId)
            .ToList();

        if (companyVacancies.Count == 0)
            return new CompanyStatistics();

        var companyName = companyVacancies.First().CompanyName;
        var totalVacancies = companyVacancies.Count;
        var salaries = companyVacancies
            .Where(v => v.Salary.HasValue)
            .Select(v => v.Salary!.Value)
            .ToList();
        
        var averageSalary = salaries.Count > 0 ? salaries.Average() : 0m;

        return new CompanyStatistics
        {
            CompanyName = companyName,
            TotalVacancies = totalVacancies,
            AverageSalary = averageSalary
        };
    }

    public List<string> GetTopPayingCompanies(List<Vacancy> vacancies, int topN)
    {
        if (vacancies == null || vacancies.Count == 0)
            return new List<string>();

        return vacancies
            .Where(v => v.Salary.HasValue)
            .GroupBy(v => v.CompanyName)
            .Select(g => new
            {
                CompanyName = g.Key,
                AverageSalary = g.Average(v => v.Salary!.Value)
            })
            .OrderByDescending(x => x.AverageSalary)
            .Take(topN)
            .Select(x => x.CompanyName)
            .ToList();
    }

    public Dictionary<string, int> GetVacancyCountByPosition(List<Vacancy> vacancies)
    {
        if (vacancies == null)
            return new Dictionary<string, int>();

        return vacancies
            .GroupBy(v => GetPositionBaseName(v.Position))
            .ToDictionary(g => g.Key, g => g.Count());
    }

    public void GetStatistics(List<Vacancy> vacancies)
    {
        if (vacancies == null || vacancies.Count == 0)
            throw new InvalidOperationException("База данных пуста");
    }

    private string GetPositionBaseName(string position)
    {
        if (string.IsNullOrWhiteSpace(position))
            return string.Empty;

        // Возвращаем первое слово из названия должности
        var parts = position.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[0] : position;
    }
}

