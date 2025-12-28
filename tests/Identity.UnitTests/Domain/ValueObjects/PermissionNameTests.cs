using Identity.Domain.ValueObjects;

namespace Identity.UnitTests.Domain.ValueObjects;

using FluentAssertions;
using Xunit;

/// <summary>
/// Unit тесты для PermissionName value object.
/// </summary>
public sealed class PermissionNameTests
{
    [Fact]
    public void Constructor_ResourceAndAction_ShouldCreatePermissionName()
    {
        // Act
        var result = new PermissionName("User", "Read");

        // Assert
        result.Resource.Should().Be("User");
        result.Action.Should().Be("Read");
        result.Field.Should().BeNull();
        result.FullName.Should().Be("User.Read");
    }

    [Fact]
    public void Constructor_ResourceActionAndField_ShouldCreatePermissionName()
    {
        // Act
        var result = new PermissionName("User", "Read", "Email");

        // Assert
        result.Resource.Should().Be("User");
        result.Action.Should().Be("Read");
        result.Field.Should().Be("Email");
        result.FullName.Should().Be("User.Email.Read");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidResource_ShouldThrowArgumentException(string? resource)
    {
        // Act & Assert
        Func<PermissionName> act = () => new PermissionName(resource!, "Read");
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidAction_ShouldThrowArgumentException(string? action)
    {
        // Act & Assert
        Func<PermissionName> act = () => new PermissionName("User", action!);
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("User.Read", "User", "Read", null)]
    [InlineData("User.Email.Read", "User", "Read", "Email")]
    public void Parse_ValidFormat_ShouldParseCorrectly(string fullName, string expectedResource, string expectedAction, string? expectedField)
    {
        // Act
        var result = PermissionName.Parse(fullName);

        // Assert
        result.Resource.Should().Be(expectedResource);
        result.Action.Should().Be(expectedAction);
        result.Field.Should().Be(expectedField);
        result.FullName.Should().Be(fullName);
    }

    [Theory]
    [InlineData("Invalid")]
    [InlineData("User")]
    [InlineData("User.Read.Write.Delete")] // 4 части - невалидно
    [InlineData("")]
    [InlineData(null)]
    public void Parse_InvalidFormat_ShouldThrowArgumentException(string? fullName)
    {
        // Act & Assert
        Func<PermissionName> act = () => PermissionName.Parse(fullName!);
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("User.Read", true)]
    [InlineData("User.Email.Read", true)]
    [InlineData("Invalid", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void TryParse_ShouldReturnCorrectResult(string? fullName, bool expectedSuccess)
    {
        // Act
        bool result = PermissionName.TryParse(fullName!, out PermissionName? permissionName);

        // Assert
        result.Should().Be(expectedSuccess);
        if (expectedSuccess)
        {
            permissionName.Should().NotBeNull();
        }
        else
        {
            permissionName.Should().BeNull();
        }
    }

    [Fact]
    public void ImplicitOperator_PermissionNameToString_ShouldReturnFullName()
    {
        // Arrange
        var permissionName = new PermissionName("User", "Read");

        // Act
        string result = permissionName;

        // Assert
        result.Should().Be("User.Read");
    }

    [Fact]
    public void ToString_ShouldReturnFullName()
    {
        // Arrange
        var permissionName = new PermissionName("User", "Read", "Email");

        // Act
        string result = permissionName.ToString();

        // Assert
        result.Should().Be("User.Email.Read");
    }

    [Fact]
    public void Equals_SamePermissionName_ShouldBeEqual()
    {
        // Arrange
        var name1 = new PermissionName("User", "Read");
        var name2 = new PermissionName("User", "Read");

        // Act & Assert
        name1.Should().Be(name2);
        (name1 == name2).Should().BeTrue();
    }
}
