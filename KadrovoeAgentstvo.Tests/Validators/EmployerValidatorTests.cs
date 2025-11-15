using NUnit.Framework;
using MicroserviceEmployer.Models;
using KadrovoeAgentstvo.Core.Validators;
using System;

namespace KadrovoeAgentstvo.Tests.Validators;

[TestFixture]
public class EmployerValidatorTests
{
    private EmployerValidator _validator;

    [SetUp]
    public void Setup()
    {
        _validator = new EmployerValidator();
    }

    [Test]
    public void ValidateEmail_ValidEmail_ReturnsTrue()
    {
        // Arrange
        var email = "ivanov@romashka.ru";

        // Act
        var result = _validator.IsValidEmail(email);

        // Assert
        Assert.IsTrue(result);
    }

    [Test]
    public void ValidateEmail_InvalidFormat_ReturnsFalse()
    {
        // Arrange
        var email = "invalid-email";

        // Act
        var result = _validator.IsValidEmail(email);

        // Assert
        Assert.IsFalse(result);
    }

    [Test]
    public void ValidateEmail_EmptyEmail_ReturnsTrue()
    {
        // Arrange
        var email = string.Empty;

        // Act
        var result = _validator.IsValidEmail(email);

        // Assert
        Assert.IsTrue(result);
    }

    [Test]
    public void ValidatePhone_ValidPhone_ReturnsTrue()
    {
        // Arrange
        var phone = "+79001234567";

        // Act
        var result = _validator.IsValidPhone(phone);

        // Assert
        Assert.IsTrue(result);
    }

    [Test]
    public void ValidatePhone_InvalidFormat_ReturnsFalse()
    {
        // Arrange
        var phone = "12345";

        // Act
        var result = _validator.IsValidPhone(phone);

        // Assert
        Assert.IsFalse(result);
    }

    [Test]
    public void ValidatePhone_EmptyPhone_ReturnsTrue()
    {
        // Arrange
        var phone = string.Empty;

        // Act
        var result = _validator.IsValidPhone(phone);

        // Assert
        Assert.IsTrue(result);
    }

    [Test]
    public void ValidateEmployer_NullEmployer_ThrowsException()
    {
        // Arrange
        Employer employer = null!;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _validator.IsValid(employer));
    }

    [Test]
    public void ValidateEmployer_ValidEmployer_ReturnsTrue()
    {
        // Arrange
        var employer = new Employer
        {
            CompanyName = "ООО Ромашка",
            ContactPerson = "Иванов И.И.",
            Phone = "+79001234567",
            Email = "ivanov@romashka.ru"
        };

        // Act
        var result = _validator.IsValid(employer);

        // Assert
        Assert.IsTrue(result);
    }

    [Test]
    public void ValidateEmployer_InvalidEmail_ReturnsFalse()
    {
        // Arrange
        var employer = new Employer
        {
            CompanyName = "ООО Ромашка",
            ContactPerson = "Иванов И.И.",
            Phone = "+79001234567",
            Email = "invalid-email"
        };

        // Act
        var result = _validator.IsValid(employer);

        // Assert
        Assert.IsFalse(result);
    }
}

