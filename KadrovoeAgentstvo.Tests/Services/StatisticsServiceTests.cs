using NUnit.Framework;
using MicroserviceVacancy.Models;
using KadrovoeAgentstvo.Core.Services;
using System.Collections.Generic;
using System;

namespace KadrovoeAgentstvo.Tests.Services;

[TestFixture]
public class StatisticsServiceTests
{
    private StatisticsService _service;
    private List<Vacancy> _testVacancies;

    [SetUp]
    public void Setup()
    {
        _service = new StatisticsService();
        _testVacancies = new List<Vacancy>
        {
            new Vacancy { Position = "Программист C#", CompanyName = "ООО Ромашка", Salary = 80000m, EmployerId = 1 },
            new Vacancy { Position = "Менеджер по продажам", CompanyName = "ООО Ромашка", Salary = 50000m, EmployerId = 1 },
            new Vacancy { Position = "Системный администратор", CompanyName = "АО Техносервис", Salary = 70000m, EmployerId = 2 },
            new Vacancy { Position = "Программист Java", CompanyName = "АО Техносервис", Salary = 90000m, EmployerId = 2 }
        };
    }

    [Test]
    public void GetCompanyStatistics_ValidEmployerId_ReturnsCorrectStats()
    {
        // Arrange
        var employerId = 1L;

        // Act
        var result = _service.GetCompanyStatistics(employerId, _testVacancies);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("ООО Ромашка", result.CompanyName);
        Assert.AreEqual(2, result.TotalVacancies);
        Assert.AreEqual(65000m, result.AverageSalary);
    }

    [Test]
    public void GetCompanyStatistics_NonExistingEmployerId_ReturnsZeroStats()
    {
        // Arrange
        var employerId = 999L;

        // Act
        var result = _service.GetCompanyStatistics(employerId, _testVacancies);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.TotalVacancies);
        Assert.AreEqual(0m, result.AverageSalary);
    }

    [Test]
    public void GetTopPayingCompanies_ValidData_ReturnsTop3()
    {
        // Act
        var result = _service.GetTopPayingCompanies(_testVacancies, 3);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("АО Техносервис", result[0]);
    }

    [Test]
    public void GetTopPayingCompanies_EmptyList_ReturnsEmptyList()
    {
        // Arrange
        var emptyList = new List<Vacancy>();

        // Act
        var result = _service.GetTopPayingCompanies(emptyList, 3);

        // Assert
        Assert.AreEqual(0, result.Count);
    }

    [Test]
    public void GetVacancyCountByPosition_ValidData_ReturnsCorrectCount()
    {
        // Act
        var result = _service.GetVacancyCountByPosition(_testVacancies);

        // Assert
        Assert.AreEqual(3, result.Count);
        Assert.IsTrue(result.ContainsKey("Программист") && result["Программист"] == 2);
        Assert.IsTrue(result.ContainsKey("Менеджер") || result.ContainsKey("Менеджер по продажам"));
        Assert.IsTrue(result.ContainsKey("Системный") || result.ContainsKey("Системный администратор"));
    }

    [Test]
    public void GetStatistics_EmptyDatabase_ThrowsException()
    {
        // Arrange
        var emptyList = new List<Vacancy>();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => 
            _service.GetStatistics(emptyList));
    }
}

