using MicroserviceVacancy.Models;

namespace KadrovoeAgentstvo.Core.Services;

public class VacancyFilter
{
    public List<Vacancy> FilterBySalary(List<Vacancy> vacancies, decimal minSalary)
    {
        if (vacancies == null)
            return new List<Vacancy>();

        return vacancies
            .Where(v => !v.Salary.HasValue || v.Salary.Value >= minSalary)
            .ToList();
    }

    public List<Vacancy> FilterByCompany(List<Vacancy> vacancies, string companyName)
    {
        if (vacancies == null || string.IsNullOrWhiteSpace(companyName))
            return new List<Vacancy>();

        return vacancies
            .Where(v => v.CompanyName.Equals(companyName, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Vacancy> FilterByPosition(List<Vacancy> vacancies, string position)
    {
        if (vacancies == null || string.IsNullOrWhiteSpace(position))
            return new List<Vacancy>();

        return vacancies
            .Where(v => v.Position.Contains(position, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Vacancy> ApplyFilters(List<Vacancy> vacancies, FilterCriteria criteria)
    {
        if (vacancies == null)
            return new List<Vacancy>();

        var result = vacancies.AsEnumerable();

        if (criteria.MinSalary.HasValue)
        {
            result = result.Where(v => !v.Salary.HasValue || v.Salary.Value >= criteria.MinSalary.Value);
        }

        if (!string.IsNullOrWhiteSpace(criteria.CompanyName))
        {
            result = result.Where(v => v.CompanyName.Equals(criteria.CompanyName, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Position))
        {
            result = result.Where(v => v.Position.Contains(criteria.Position, StringComparison.OrdinalIgnoreCase));
        }

        return result.ToList();
    }
}

public class FilterCriteria
{
    public decimal? MinSalary { get; set; }
    public string? CompanyName { get; set; }
    public string? Position { get; set; }
}

