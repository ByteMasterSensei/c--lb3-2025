using NUnit.Framework;
using MicroserviceVacancy.Models;
using KadrovoeAgentstvo.Core.Validators;

namespace KadrovoeAgentstvo.Tests.Validators;

[TestFixture]
public class VacancyValidatorTests
{
    private VacancyValidator _validator;

    [SetUp]
    public void Setup()
    {
        _validator = new VacancyValidator();
    }

    [Test]
    public void ValidateVacancy_ValidData_ReturnsTrue()
    {
        // Arrange
        var vacancy = new Vacancy
        {
            Position = "Программист C#",
            CompanyName = "ООО Ромашка",
            Salary = 80000.00m,
            EmployerId = 1
        };

        // Act
        var result = _validator.IsValid(vacancy);

        // Assert
        Assert.IsTrue(result);
    }

    [Test]
    public void ValidateVacancy_EmptyPosition_ReturnsFalse()
    {
        // Arrange
        var vacancy = new Vacancy
        {
            Position = string.Empty,
            CompanyName = "ООО Ромашка",
            Salary = 80000.00m,
            EmployerId = 1
        };

        // Act
        var result = _validator.IsValid(vacancy);

        // Assert
        Assert.IsFalse(result);
    }

    [Test]
    public void ValidateVacancy_NegativeSalary_ReturnsFalse()
    {
        // Arrange
        var vacancy = new Vacancy
        {
            Position = "Программист C#",
            CompanyName = "ООО Ромашка",
            Salary = -1000.00m,
            EmployerId = 1
        };

        // Act
        var result = _validator.IsValid(vacancy);

        // Assert
        Assert.IsFalse(result);
    }

    [Test]
    public void ValidateVacancy_EmptyCompanyName_ReturnsFalse()
    {
        // Arrange
        var vacancy = new Vacancy
        {
            Position = "Программист C#",
            CompanyName = string.Empty,
            Salary = 80000.00m,
            EmployerId = 1
        };

        // Act
        var result = _validator.IsValid(vacancy);

        // Assert
        Assert.IsFalse(result);
    }

    [Test]
    public void ValidateVacancy_NullSalary_ReturnsTrue()
    {
        // Arrange
        var vacancy = new Vacancy
        {
            Position = "Программист C#",
            CompanyName = "ООО Ромашка",
            Salary = null,
            EmployerId = 1
        };

        // Act
        var result = _validator.IsValid(vacancy);

        // Assert
        Assert.IsTrue(result);
    }
}

