namespace Identity.UnitTests.Application.Common.Metrics;

using System.Linq;

using FluentAssertions;
using Metrics = Identity.Application.Common.Metrics;
using Xunit;

/// <summary>
/// Unit тесты для EntityType smart enum.
/// </summary>
public sealed class EntityTypeTests
{
    [Theory]
    [InlineData("CreateUserCommand", "User")]
    [InlineData("GetUserQuery", "User")]
    [InlineData("CreateTenantCommand", "Tenant")]
    [InlineData("GetTenantQuery", "Tenant")]
    [InlineData("CreateRoleCommand", "Role")]
    [InlineData("GetRoleQuery", "Role")]
    [InlineData("CreatePermissionCommand", "Permission")]
    [InlineData("GetPermissionQuery", "Permission")]
    [InlineData("UnknownCommand", "Unknown")]
    [InlineData("", "Unknown")]
    [InlineData(null, "Unknown")]
    public void FromRequestName_ShouldReturnCorrectEntityType(string? requestName, string expectedType)
    {
        // Arrange
        Metrics.EntityType expected = expectedType switch
        {
            "User" => Metrics.EntityType.User,
            "Tenant" => Metrics.EntityType.Tenant,
            "Role" => Metrics.EntityType.Role,
            "Permission" => Metrics.EntityType.Permission,
            "Unknown" => Metrics.EntityType.Unknown,
            _ => Metrics.EntityType.Unknown
        };

        // Act
        var result = Metrics.EntityType.FromRequestName(requestName!);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void FromRequestName_CaseInsensitive_ShouldWork()
    {
        // Act
        var result1 = Metrics.EntityType.FromRequestName("createUserCommand");
        var result2 = Metrics.EntityType.FromRequestName("CREATEUSERCOMMAND");

        // Assert
        result1.Should().Be(Metrics.EntityType.User);
        result2.Should().Be(Metrics.EntityType.User);
    }

    [Fact]
    public void ImplicitOperator_EntityTypeToString_ShouldReturnValue()
    {
        // Act
        string result = Metrics.EntityType.User;

        // Assert
        result.Should().Be("User");
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Act
        string result = Metrics.EntityType.User.ToString();

        // Assert
        result.Should().Be("User");
    }

    [Fact]
    public void AllEntityTypes_ShouldHaveUniqueValues()
    {
        // Arrange
        Metrics.EntityType[] entities =
        [
            Metrics.EntityType.User,
            Metrics.EntityType.Tenant,
            Metrics.EntityType.Role,
            Metrics.EntityType.Permission,
            Metrics.EntityType.Unknown
        ];

        // Act
        var values = entities.Select(e => e.Value).ToList();

        // Assert
        values.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Equals_SameEntityType_ShouldBeEqual()
    {
        // Arrange
        Metrics.EntityType type1 = Metrics.EntityType.User;
        Metrics.EntityType type2 = Metrics.EntityType.User;

        // Act & Assert
        type1.Should().Be(type2);
        (type1 == type2).Should().BeTrue();
    }
}
