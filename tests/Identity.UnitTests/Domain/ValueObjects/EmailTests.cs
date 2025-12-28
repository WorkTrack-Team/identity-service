using Identity.Domain.ValueObjects;

namespace Identity.UnitTests.Domain.ValueObjects;

using FluentAssertions;
using Xunit;

/// <summary>
/// Unit тесты для Email value object.
/// </summary>
public sealed class EmailTests
{
    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user.name@domain.co.uk")]
    [InlineData("user+tag@example.com")]
    [InlineData("user123@test-domain.com")]
    public void Constructor_ValidEmail_ShouldCreateEmail(string email)
    {
        // Arrange
        ArgumentNullException.ThrowIfNull(email);

        // Act
        var result = new Email(email);

        // Assert
#pragma warning disable CA1308 // Normalize strings to uppercase - email addresses should be lowercase
        result.Value.Should().Be(email.ToLowerInvariant().Trim());
#pragma warning restore CA1308
    }

    [Theory]
    [InlineData("  TEST@EXAMPLE.COM  ", "test@example.com")]
    [InlineData("  User@Domain.Com  ", "user@domain.com")]
    public void Constructor_EmailWithWhitespace_ShouldTrimAndLowercase(string input, string expected)
    {
        // Act
        var result = new Email(input);

        // Assert
        result.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    [InlineData("user@domain")]
    [InlineData("user name@example.com")]
    public void Constructor_InvalidEmail_ShouldThrowArgumentException(string? email)
    {
        // Act & Assert
        Func<Email> act = () => new Email(email!);
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("test@example.com", true)]
    [InlineData("user@domain.co.uk", true)]
    [InlineData("invalid", false)]
    [InlineData("@example.com", false)]
    [InlineData("user@", false)]
    [InlineData(null, false)]
    [InlineData("", false)]
    public void IsValid_ShouldReturnCorrectResult(string? email, bool expected)
    {
        // Act
        bool result = Email.IsValid(email!);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void ImplicitOperator_EmailToString_ShouldReturnValue()
    {
        // Arrange
        var email = new Email("test@example.com");

        // Act
        string result = email;

        // Assert
        result.Should().Be("test@example.com");
    }

    [Fact]
    public void ExplicitOperator_StringToEmail_ShouldCreateEmail()
    {
        // Act
        var result = (Email)"test@example.com";

        // Assert
        result.Value.Should().Be("test@example.com");
    }

    [Fact]
    public void FromString_ValidEmail_ShouldCreateEmail()
    {
        // Act
        var result = Email.FromString("test@example.com");

        // Assert
        result.Value.Should().Be("test@example.com");
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Arrange
        var email = new Email("test@example.com");

        // Act
        string result = email.ToString();

        // Assert
        result.Should().Be("test@example.com");
    }

    [Fact]
    public void Equals_SameEmail_ShouldBeEqual()
    {
        // Arrange
        var email1 = new Email("test@example.com");
        var email2 = new Email("test@example.com");

        // Act & Assert
        email1.Should().Be(email2);
        (email1 == email2).Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentEmail_ShouldNotBeEqual()
    {
        // Arrange
        var email1 = new Email("test1@example.com");
        var email2 = new Email("test2@example.com");

        // Act & Assert
        email1.Should().NotBe(email2);
        (email1 != email2).Should().BeTrue();
    }
}
