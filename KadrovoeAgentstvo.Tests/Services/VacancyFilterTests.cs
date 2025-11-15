using NUnit.Framework;
using MicroserviceVacancy.Models;
using KadrovoeAgentstvo.Core.Services;
using System.Collections.Generic;
using System.Linq;

namespace KadrovoeAgentstvo.Tests.Services;

[TestFixture]
public class VacancyFilterTests
{
    private VacancyFilter _filter;
    private List<Vacancy> _testVacancies;

    [SetUp]
    public void Setup()
    {
        _filter = new VacancyFilter();
        _testVacancies = new List<Vacancy>
        {
            new Vacancy { Position = "Программист C#", CompanyName = "ООО Ромашка", Salary = 80000m },
            new Vacancy { Position = "Менеджер по продажам", CompanyName = "ООО Ромашка", Salary = 50000m },
            new Vacancy { Position = "Системный администратор", CompanyName = "АО Техносервис", Salary = 70000m },
            new Vacancy { Position = "Программист Java", CompanyName = "АО Техносервис", Salary = 90000m }
        };
    }

    [Test]
    public void FilterBySalary_MinSalary50000_ReturnsCorrectVacancies()
    {
        // Arrange
        var minSalary = 50000m;

        // Act
        var result = _filter.FilterBySalary(_testVacancies, minSalary);

        // Assert
        Assert.AreEqual(4, result.Count);
        Assert.IsTrue(result.All(v => !v.Salary.HasValue || v.Salary.Value >= minSalary));
    }

    [Test]
    public void FilterBySalary_MinSalary75000_ReturnsCorrectVacancies()
    {
        // Arrange
        var minSalary = 75000m;

        // Act
        var result = _filter.FilterBySalary(_testVacancies, minSalary);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.All(v => v.Salary.HasValue && v.Salary.Value >= minSalary));
    }

    [Test]
    public void FilterByCompany_ExistingCompany_ReturnsVacancies()
    {
        // Arrange
        var companyName = "ООО Ромашка";

        // Act
        var result = _filter.FilterByCompany(_testVacancies, companyName);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.All(v => v.CompanyName == companyName));
    }

    [Test]
    public void FilterByCompany_NonExistingCompany_ReturnsEmptyList()
    {
        // Arrange
        var companyName = "Несуществующая компания";

        // Act
        var result = _filter.FilterByCompany(_testVacancies, companyName);

        // Assert
        Assert.AreEqual(0, result.Count);
    }

    [Test]
    public void FilterByPosition_PartialMatch_ReturnsMatchingVacancies()
    {
        // Arrange
        var position = "Программист";

        // Act
        var result = _filter.FilterByPosition(_testVacancies, position);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.All(v => v.Position.Contains(position)));
    }

    [Test]
    public void FilterByMultipleCriteria_ValidCriteria_ReturnsFilteredList()
    {
        // Arrange
        var criteria = new FilterCriteria
        {
            MinSalary = 70000m,
            CompanyName = "АО Техносервис"
        };

        // Act
        var result = _filter.ApplyFilters(_testVacancies, criteria);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.All(v => v.CompanyName == criteria.CompanyName));
        Assert.IsTrue(result.All(v => !v.Salary.HasValue || v.Salary.Value >= criteria.MinSalary));
    }
}

