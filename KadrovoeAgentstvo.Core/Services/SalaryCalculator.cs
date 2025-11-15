using MicroserviceVacancy.Models;

namespace KadrovoeAgentstvo.Core.Services;

public class SalaryCalculator
{
    public decimal CalculateAverage(List<Vacancy> vacancies)
    {
        if (vacancies == null || vacancies.Count == 0)
            return 0m;

        var salaries = vacancies
            .Where(v => v.Salary.HasValue)
            .Select(v => v.Salary!.Value)
            .ToList();

        if (salaries.Count == 0)
            return 0m;

        return salaries.Average();
    }

    public decimal CalculateNetSalary(decimal gross)
    {
        const decimal taxRate = 0.13m;
        return gross * (1 - taxRate);
    }

    public (decimal min, decimal max) GetSalaryRange(List<Vacancy> vacancies)
    {
        if (vacancies == null || vacancies.Count == 0)
            return (0m, 0m);

        var salaries = vacancies
            .Where(v => v.Salary.HasValue)
            .Select(v => v.Salary!.Value)
            .ToList();

        if (salaries.Count == 0)
            return (0m, 0m);

        return (salaries.Min(), salaries.Max());
    }
}

