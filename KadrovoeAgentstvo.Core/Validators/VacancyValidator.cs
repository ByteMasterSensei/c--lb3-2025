using MicroserviceVacancy.Models;

namespace KadrovoeAgentstvo.Core.Validators;

public class VacancyValidator
{
    public bool IsValid(Vacancy vacancy)
    {
        if (vacancy == null)
            return false;

        if (string.IsNullOrWhiteSpace(vacancy.Position))
            return false;

        if (string.IsNullOrWhiteSpace(vacancy.CompanyName))
            return false;

        if (vacancy.Salary.HasValue && vacancy.Salary.Value < 0)
            return false;

        return true;
    }
}

