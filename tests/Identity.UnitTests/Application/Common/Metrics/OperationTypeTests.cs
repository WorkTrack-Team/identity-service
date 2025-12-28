namespace Identity.UnitTests.Application.Common.Metrics;

using System.Linq;

using FluentAssertions;
using Metrics = Identity.Application.Common.Metrics;
using Xunit;

/// <summary>
/// Unit тесты для OperationType smart enum.
/// </summary>
public sealed class OperationTypeTests
{
    [Theory]
    [InlineData("CreateUserCommand", "Create")]
    [InlineData("CreateTenantCommand", "Create")]
    [InlineData("UpdateUserCommand", "Update")]
    [InlineData("DeleteUserCommand", "Delete")]
    [InlineData("GetUserQuery", "Get")]
    [InlineData("AssignRoleToUserCommand", "AssignRole")]
    [InlineData("RemoveRoleFromUserCommand", "RemoveRole")]
    [InlineData("AddPermissionToRoleCommand", "AddPermission")]
    [InlineData("RemovePermissionFromRoleCommand", "RemoveRole")]
    [InlineData("GetUserPermissionsQuery", "Get")]
    [InlineData("UnknownCommand", "Unknown")]
    [InlineData("", "Unknown")]
    [InlineData(null, "Unknown")]
    public void FromRequestName_ShouldReturnCorrectOperationType(string? requestName, string expectedType)
    {
        // Arrange
        Metrics.OperationType expected = expectedType switch
        {
            "Create" => Metrics.OperationType.Create,
            "Update" => Metrics.OperationType.Update,
            "Delete" => Metrics.OperationType.Delete,
            "Get" => Metrics.OperationType.Get,
            "AssignRole" => Metrics.OperationType.AssignRole,
            "RemoveRole" => Metrics.OperationType.RemoveRole,
            "AddPermission" => Metrics.OperationType.AddPermission,
            "Unknown" => Metrics.OperationType.Unknown,
            _ => Metrics.OperationType.Unknown
        };

        // Act
        var result = Metrics.OperationType.FromRequestName(requestName!);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void FromRequestName_CaseInsensitive_ShouldWork()
    {
        // Act
        var result1 = Metrics.OperationType.FromRequestName("createUserCommand");
        var result2 = Metrics.OperationType.FromRequestName("CREATEUSERCOMMAND");

        // Assert
        result1.Should().Be(Metrics.OperationType.Create);
        result2.Should().Be(Metrics.OperationType.Create);
    }

    [Fact]
    public void ImplicitOperator_OperationTypeToString_ShouldReturnValue()
    {
        // Act
        string result = Metrics.OperationType.Create;

        // Assert
        result.Should().Be("create");
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Act
        string result = Metrics.OperationType.Create.ToString();

        // Assert
        result.Should().Be("create");
    }

    [Fact]
    public void AllOperationTypes_ShouldHaveUniqueValues()
    {
        // Arrange
        Metrics.OperationType[] operations =
        [
            Metrics.OperationType.Create,
            Metrics.OperationType.Update,
            Metrics.OperationType.Delete,
            Metrics.OperationType.Get,
            Metrics.OperationType.AssignRole,
            Metrics.OperationType.RemoveRole,
            Metrics.OperationType.AddPermission,
            Metrics.OperationType.RemovePermission,
            Metrics.OperationType.GetPermissions,
            Metrics.OperationType.Unknown
        ];

        // Act
        var values = operations.Select(o => o.Value).ToList();

        // Assert
        values.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Equals_SameOperationType_ShouldBeEqual()
    {
        // Arrange
        Metrics.OperationType type1 = Metrics.OperationType.Create;
        Metrics.OperationType type2 = Metrics.OperationType.Create;

        // Act & Assert
        type1.Should().Be(type2);
        (type1 == type2).Should().BeTrue();
    }
}
