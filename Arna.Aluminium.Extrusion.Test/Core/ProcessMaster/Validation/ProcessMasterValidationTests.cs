using Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ProcessMaster.Validation;

public class ProcessMasterValidationTests
{
    private readonly CreateProcessMasterCommandValidator _validator = new();

    [Fact]
    public void CreateProcessMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateProcessMasterCommand(new CreateProcessMasterDto
        {
            BranchId = 1,
            ProcessCode = "PRC-AGEING",
            ProcessName = "Artificial Ageing Heat Treatment",
            ProcessCategory = "Thermal",
            Description = "Thermal precipitation hardening in ageing oven (T5/T6 temper)",
            IsActive = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateProcessMasterValidator_WhenProcessCodeEmpty_ShouldFail()
    {
        var command = new CreateProcessMasterCommand(new CreateProcessMasterDto
        {
            BranchId = 1,
            ProcessCode = "",
            ProcessName = "Extrusion Pressing",
            ProcessCategory = "Primary"
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ProcessCode"));
    }

    [Fact]
    public void CreateProcessMasterValidator_WhenProcessCategoryEmpty_ShouldFail()
    {
        var command = new CreateProcessMasterCommand(new CreateProcessMasterDto
        {
            BranchId = 1,
            ProcessCode = "PRC-PRESS",
            ProcessName = "Extrusion Pressing",
            ProcessCategory = ""
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ProcessCategory"));
    }
}
