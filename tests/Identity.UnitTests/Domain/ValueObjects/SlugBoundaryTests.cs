namespace Identity.UnitTests.Domain.ValueObjects;

using Identity.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

/// <summary>
/// Тесты для граничных случаев Slug value object.
/// </summary>
public sealed class SlugBoundaryTests
{
    [Fact]
    public void Constructor_Slug_MinimumLength_ShouldWork()
    {
        // Arrange
        string minSlug = "abc"; // Минимальная длина (3 символа)

        // Act
        var result = new Slug(minSlug);

        // Assert
        result.Value.Should().Be("abc");
    }

    [Fact]
    public void Constructor_Slug_MaximumLength_ShouldWork()
    {
        // Arrange
        string maxSlug = new ('a', 100); // Максимальная длина (100 символов)

        // Act
        var result = new Slug(maxSlug);

        // Assert
        result.Value.Should().Be(maxSlug);
        result.Value.Length.Should().Be(100);
    }

    [Fact]
    public void Constructor_Slug_OneCharLessThanMinimum_ShouldThrow()
    {
        // Arrange
        string tooShort = "ab"; // На 1 символ меньше минимума

        // Act & Assert
        Func<Slug> act = () => new Slug(tooShort);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*between 3 and 100*");
    }

    [Fact]
    public void Constructor_Slug_OneCharMoreThanMaximum_ShouldThrow()
    {
        // Arrange
        string tooLong = new ('a', 101); // На 1 символ больше максимума

        // Act & Assert
        Func<Slug> act = () => new Slug(tooLong);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*between 3 and 100*");
    }

    [Fact]
    public void FromString_Slug_WithMultipleSpaces_ShouldNormalize()
    {
        // Arrange
        string input = "  Multiple    Spaces   Here  ";

        // Act
        var result = Slug.FromString(input);

        // Assert
        result.Value.Should().Be("multiple-spaces-here");
    }

    [Fact]
    public void FromString_Slug_WithSpecialCharacters_ShouldRemoveThem()
    {
        // Arrange
        string input = "Test@Slug#With$Special%Chars";

        // Act
        var result = Slug.FromString(input);

        // Assert
        result.Value.Should().Be("testslugwithspecialchars");
    }

    [Fact]
    public void Constructor_Slug_Invariant_ValueAlwaysLowercase()
    {
        // Arrange & Act
        var slug1 = new Slug("TEST-SLUG");
        var slug2 = new Slug("Test-Slug");

        // Assert
        slug1.Value.Should().Be("test-slug");
        slug2.Value.Should().Be("test-slug");
        // Инвариант: slug всегда lowercase
    }

    [Fact]
    public void Constructor_Slug_Invariant_ValueAlwaysTrimmed()
    {
        // Arrange & Act
        var slug1 = new Slug("  test-slug  ");
        var slug2 = new Slug("test-slug");

        // Assert
        slug1.Value.Should().Be("test-slug");
        slug2.Value.Should().Be("test-slug");
        // Инвариант: slug всегда trimmed
    }
}
