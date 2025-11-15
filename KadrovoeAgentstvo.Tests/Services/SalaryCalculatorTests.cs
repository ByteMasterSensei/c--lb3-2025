using NUnit.Framework;
using MicroserviceVacancy.Models;
using KadrovoeAgentstvo.Core.Services;
using System.Collections.Generic;
using System.Linq;

namespace KadrovoeAgentstvo.Tests.Services;

[TestFixture]
public class SalaryCalculatorTests
{
    private SalaryCalculator _calculator;

    [SetUp]
    public void Setup()
    {
        _calculator = new SalaryCalculator();
    }

    [Test]
    public void CalculateAverageSalary_ValidVacancies_ReturnsCorrectAverage()
    {
        // Arrange
        var vacancies = new List<Vacancy>
        {
            new Vacancy { Salary = 80000.0m },
            new Vacancy { Salary = 50000.0m },
            new Vacancy { Salary = 70000.0m }
        };

        // Act
        var result = _calculator.CalculateAverage(vacancies);

        // Assert
        Assert.That(result, Is.EqualTo(66666.67m).Within(0.01m));
    }

    [Test]
    public void CalculateAverageSalary_EmptyList_ReturnsZero()
    {
        // Arrange
        var vacancies = new List<Vacancy>();

        // Act
        var result = _calculator.CalculateAverage(vacancies);

        // Assert
        Assert.AreEqual(0m, result);
    }

    [Test]
    public void CalculateAverageSalary_WithNullSalaries_IgnoresNulls()
    {
        // Arrange
        var vacancies = new List<Vacancy>
        {
            new Vacancy { Salary = 80000m },
            new Vacancy { Salary = null },
            new Vacancy { Salary = 50000m }
        };

        // Act
        var result = _calculator.CalculateAverage(vacancies);

        // Assert
        Assert.AreEqual(65000m, result);
    }

    [Test]
    public void CalculateNetSalary_ValidGross_ReturnsCorrectNet()
    {
        // Arrange
        var grossSalary = 100000m;

        // Act
        var result = _calculator.CalculateNetSalary(grossSalary);

        // Assert
        Assert.AreEqual(87000m, result);
    }

    [Test]
    public void CalculateNetSalary_ZeroGross_ReturnsZero()
    {
        // Arrange
        var grossSalary = 0m;

        // Act
        var result = _calculator.CalculateNetSalary(grossSalary);

        // Assert
        Assert.AreEqual(0m, result);
    }

    [Test]
    public void GetSalaryRange_ValidVacancies_ReturnsMinMax()
    {
        // Arrange
        var vacancies = new List<Vacancy>
        {
            new Vacancy { Salary = 80000m },
            new Vacancy { Salary = 50000m },
            new Vacancy { Salary = 70000m },
            new Vacancy { Salary = 95000m }
        };

        // Act
        var (min, max) = _calculator.GetSalaryRange(vacancies);

        // Assert
        Assert.AreEqual(50000m, min);
        Assert.AreEqual(95000m, max);
    }

    [Test]
    public void GetSalaryRange_EmptyList_ReturnsZeroZero()
    {
        // Arrange
        var vacancies = new List<Vacancy>();

        // Act
        var (min, max) = _calculator.GetSalaryRange(vacancies);

        // Assert
        Assert.AreEqual(0m, min);
        Assert.AreEqual(0m, max);
    }
}

