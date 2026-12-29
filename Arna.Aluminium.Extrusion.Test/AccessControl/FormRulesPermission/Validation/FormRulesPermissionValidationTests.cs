using Arna.Aluminium.Extrusion.Application.AccessControl.FormRulesPermission.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using System.Collections.Generic;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.FormRulesPermission.Validation;

public class FormRulesPermissionValidationTests
{
    private readonly SaveFormPermissionCommandValidator _validator = new();

    [Fact]
    public void SaveFormPermissionValidator_WhenValid_ShouldPassValidation()
    {
        var command = new SaveFormPermissionCommand(new SaveFormPermissionDto
        {
            RoleId = 2,
            FormRules = new Dictionary<string, Dictionary<string, bool>>
            {
                ["1"] = new()
                {
                    ["VIEW"] = true,
                    ["ADD"] = true,
                    ["EDIT"] = false
                }
            }
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void SaveFormPermissionValidator_WhenRoleIdZero_ShouldFail()
    {
        var command = new SaveFormPermissionCommand(new SaveFormPermissionDto
        {
            RoleId = 0,
            FormRules = new Dictionary<string, Dictionary<string, bool>>
            {
                ["1"] = new() { ["VIEW"] = true }
            }
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("RoleId"));
    }

    [Fact]
    public void SaveFormPermissionValidator_WhenFormRulesEmpty_ShouldFail()
    {
        var command = new SaveFormPermissionCommand(new SaveFormPermissionDto
        {
            RoleId = 2,
            FormRules = new Dictionary<string, Dictionary<string, bool>>() // Empty
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("FormRules"));
    }
}
