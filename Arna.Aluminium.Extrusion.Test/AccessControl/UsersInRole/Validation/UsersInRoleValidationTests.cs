using Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Enums;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.UsersInRole.Validation;

public class UsersInRoleValidationTests
{
    private readonly CreateUsersInRoleCommandValidator _validator = new();

    [Fact]
    public void CreateUsersInRoleValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateUsersInRoleCommand(new CreateUsersInRoleDto
        {
            UserId = 1,
            RoleId = 2,
            BranchId = 1,
            AccessScope = AccessScope.Plant
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateUsersInRoleValidator_WhenUserIdZero_ShouldFail()
    {
        var command = new CreateUsersInRoleCommand(new CreateUsersInRoleDto
        {
            UserId = 0,
            RoleId = 2,
            BranchId = 1
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("UserId"));
    }

    [Fact]
    public void CreateUsersInRoleValidator_WhenRoleIdZero_ShouldFail()
    {
        var command = new CreateUsersInRoleCommand(new CreateUsersInRoleDto
        {
            UserId = 1,
            RoleId = 0,
            BranchId = 1
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("RoleId"));
    }
}
