using Identity.Domain.ValueObjects;

namespace Identity.UnitTests.Domain.ValueObjects;

using FluentAssertions;
using Xunit;

/// <summary>
/// Unit тесты для Slug value object.
/// </summary>
public sealed class SlugTests
{
    [Theory]
    [InlineData("valid-slug")]
    [InlineData("test-slug-123")]
    [InlineData("a-b-c")]
    [InlineData("123-456")]
    public void Constructor_ValidSlug_ShouldCreateSlug(string slug)
    {
        // Arrange
        ArgumentNullException.ThrowIfNull(slug);

        // Act
        var result = new Slug(slug);

        // Assert
#pragma warning disable CA1308 // Normalize strings to uppercase - slugs should be lowercase
        result.Value.Should().Be(slug.ToLowerInvariant().Trim());
#pragma warning restore CA1308
    }

    [Theory]
    [InlineData("  TEST-SLUG  ", "test-slug")]
    [InlineData("  Valid-Slug  ", "valid-slug")]
    public void Constructor_SlugWithWhitespace_ShouldTrimAndLowercase(string input, string expected)
    {
        // Act
        var result = new Slug(input);

        // Assert
        result.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ab")] // Too short
    [InlineData("invalid slug")] // Contains space
    [InlineData("Invalid_Slug")] // Contains underscore
    [InlineData("Invalid.Slug")] // Contains dot
    public void Constructor_InvalidSlug_ShouldThrowArgumentException(string? slug)
    {
        // Act & Assert
        Func<Slug> act = () => new Slug(slug!);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_InvalidSlug_TooLong_ShouldThrowArgumentException()
    {
        // Arrange
        string longSlug = new ('a', 101); // Too long

        // Act & Assert
        Func<Slug> act = () => new Slug(longSlug);
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("valid-slug", true)]
    [InlineData("test-slug-123", true)]
    [InlineData("invalid slug", false)]
    [InlineData("ab", false)] // Too short
    [InlineData(null, false)]
    [InlineData("", false)]
    public void IsValid_ShouldReturnCorrectResult(string? slug, bool expected)
    {
        // Act
        bool result = Slug.IsValid(slug!);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("Test Slug", "test-slug")]
    [InlineData("My Test Slug", "my-test-slug")]
    [InlineData("  Multiple   Spaces  ", "multiple-spaces")]
    [InlineData("Special@Chars#Here", "specialcharshere")]
    [InlineData("--Leading--Trailing--", "leading-trailing")]
    public void FromString_ShouldNormalizeString(string input, string expected)
    {
        // Act
        var result = Slug.FromString(input);

        // Assert
        result.Value.Should().Be(expected);
    }

    [Fact]
    public void ImplicitOperator_SlugToString_ShouldReturnValue()
    {
        // Arrange
        var slug = new Slug("test-slug");

        // Act
        string result = slug;

        // Assert
        result.Should().Be("test-slug");
    }

    [Fact]
    public void ExplicitOperator_StringToSlug_ShouldCreateSlug()
    {
        // Act
        var result = (Slug)"test-slug";

        // Assert
        result.Value.Should().Be("test-slug");
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Arrange
        var slug = new Slug("test-slug");

        // Act
        string result = slug.ToString();

        // Assert
        result.Should().Be("test-slug");
    }

    [Fact]
    public void Equals_SameSlug_ShouldBeEqual()
    {
        // Arrange
        var slug1 = new Slug("test-slug");
        var slug2 = new Slug("test-slug");

        // Act & Assert
        slug1.Should().Be(slug2);
        (slug1 == slug2).Should().BeTrue();
    }
}
