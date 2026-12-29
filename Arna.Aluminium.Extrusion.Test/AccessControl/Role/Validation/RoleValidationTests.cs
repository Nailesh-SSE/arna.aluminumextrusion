using Arna.Aluminium.Extrusion.Application.AccessControl.Role.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Role.Validation;

public class RoleValidationTests
{
    private readonly CreateRoleCommandValidator _validator = new();

    [Fact]
    public void CreateRoleValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateRoleCommand(new CreateRoleDto
        {
            BranchId = 1,
            RoleName = "Extrusion Press Supervisor",
            RoleLevel = 2,
            IsActive = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateRoleValidator_WhenRoleNameEmpty_ShouldFail()
    {
        var command = new CreateRoleCommand(new CreateRoleDto
        {
            RoleName = "",
            RoleLevel = 2
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("RoleName"));
    }

    [Fact]
    public void CreateRoleValidator_WhenRoleLevelZero_ShouldFail()
    {
        var command = new CreateRoleCommand(new CreateRoleDto
        {
            RoleName = "QA Auditor",
            RoleLevel = 0
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("RoleLevel"));
    }
}
