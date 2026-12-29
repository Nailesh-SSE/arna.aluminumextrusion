using Arna.Aluminium.Extrusion.Application.Core.MachineType.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MachineType.Validation;

public class MachineTypeValidationTests
{
    private readonly CreateMachineTypeCommandValidator _validator = new();

    [Fact]
    public void CreateMachineTypeValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateMachineTypeCommand(new CreateMachineTypeDto
        {
            BranchId = 1,
            MachineTypeCode = "MT-STRETCH",
            MachineTypeName = "Hydraulic Profile Stretcher",
            Description = "Straightens and stress-relieves extruded aluminium profiles",
            IsActive = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateMachineTypeValidator_WhenMachineTypeCodeEmpty_ShouldFail()
    {
        var command = new CreateMachineTypeCommand(new CreateMachineTypeDto
        {
            BranchId = 1,
            MachineTypeCode = "",
            MachineTypeName = "Hydraulic Stretcher"
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("MachineTypeCode"));
    }

    [Fact]
    public void CreateMachineTypeValidator_WhenMachineTypeNameEmpty_ShouldFail()
    {
        var command = new CreateMachineTypeCommand(new CreateMachineTypeDto
        {
            BranchId = 1,
            MachineTypeCode = "MT-01",
            MachineTypeName = ""
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("MachineTypeName"));
    }
}
