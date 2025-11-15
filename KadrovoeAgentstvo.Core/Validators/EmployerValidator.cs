using MicroserviceEmployer.Models;
using System.Text.RegularExpressions;

namespace KadrovoeAgentstvo.Core.Validators;

public class EmployerValidator
{
    public bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return true;

        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, emailPattern);
    }

    public bool IsValidPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return true;

        var phonePattern = @"^\+7\d{10}$";
        return Regex.IsMatch(phone, phonePattern);
    }

    public bool IsValid(Employer employer)
    {
        if (employer == null)
            throw new ArgumentNullException(nameof(employer));

        if (!IsValidEmail(employer.Email ?? string.Empty))
            return false;

        if (!IsValidPhone(employer.Phone ?? string.Empty))
            return false;

        return true;
    }
}

