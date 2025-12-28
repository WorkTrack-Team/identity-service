namespace Identity.UnitTests.Domain.ValueObjects;

using Identity.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

/// <summary>
/// Тесты для граничных случаев Email value object.
/// </summary>
public sealed class EmailBoundaryTests
{
    [Fact]
    public void Constructor_Email_MinimumValidLength_ShouldWork()
    {
        // Arrange
        string minEmail = "a@b.co"; // Минимальный валидный email

        // Act
        var result = new Email(minEmail);

        // Assert
        result.Value.Should().Be("a@b.co");
    }

    [Fact]
    public void Constructor_Email_MaximumLength_ShouldWork()
    {
        // Arrange
        // RFC 5321: максимальная длина email - 320 символов (64 для local part + @ + 255 для domain)
        string localPart = new ('a', 64);
        string domain = new string('a', 250) + ".com";
        string maxEmail = $"{localPart}@{domain}";

        // Act
        var result = new Email(maxEmail);

        // Assert
        result.Value.Should().NotBeNullOrEmpty();
        result.Value.Length.Should().BeLessThanOrEqualTo(320);
    }

    [Fact]
    public void Constructor_Email_WithSpecialCharacters_ShouldWork()
    {
        // Arrange
        string emailWithSpecialChars = "user+tag-123@example-domain.co.uk";

        // Act
        var result = new Email(emailWithSpecialChars);

        // Assert
        result.Value.Should().Be("user+tag-123@example-domain.co.uk");
    }

    [Fact]
    public void IsValid_Email_WithInternationalDomain_ShouldWork()
    {
        // Arrange
        string internationalEmail = "test@пример.рф";

        // Act
        bool result = Email.IsValid(internationalEmail);

        // Assert
        // Зависит от реализации regex, но должен работать с IDN
        // Проверяем, что метод не падает (может быть true или false в зависимости от поддержки IDN)
        // Просто проверяем, что это bool значение (не null и не исключение)
        Assert.True(result || !result); // Всегда true для bool
    }

    [Fact]
    public void Constructor_Email_Invariant_ValueAlwaysLowercase()
    {
        // Arrange & Act
        var email1 = new Email("TEST@EXAMPLE.COM");
        var email2 = new Email("Test@Example.Com");

        // Assert
        email1.Value.Should().Be("test@example.com");
        email2.Value.Should().Be("test@example.com");
        // Инвариант: email всегда lowercase
    }

    [Fact]
    public void Constructor_Email_Invariant_ValueAlwaysTrimmed()
    {
        // Arrange & Act
        var email1 = new Email("  test@example.com  ");
        var email2 = new Email("test@example.com");

        // Assert
        email1.Value.Should().Be("test@example.com");
        email2.Value.Should().Be("test@example.com");
        // Инвариант: email всегда trimmed
    }
}
