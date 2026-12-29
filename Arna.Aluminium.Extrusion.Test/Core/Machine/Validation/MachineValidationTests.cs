using Arna.Aluminium.Extrusion.Application.Core.Machine.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Machine.Validation;

public class MachineValidationTests
{
    private readonly CreateMachineCommandValidator _validator = new();

    [Fact]
    public void CreateMachineValidator_WhenValidExtrusionPress_ShouldPassValidation()
    {
        var command = new CreateMachineCommand(new CreateMachineDto
        {
            BranchId = 1,
            PlantId = 1,
            MachineTypeId = 1,
            StatusId = 1,
            MachineCode = "PRS-3300T",
            MachineName = "3300-Ton Heavy Industrial Direct Extrusion Press",
            IsActive = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateMachineValidator_WhenMachineCodeEmpty_ShouldFail()
    {
        var command = new CreateMachineCommand(new CreateMachineDto
        {
            BranchId = 1,
            PlantId = 1,
            MachineTypeId = 1,
            StatusId = 1,
            MachineCode = "",
            MachineName = "Extrusion Press"
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("MachineCode"));
    }

    [Fact]
    public void CreateMachineValidator_WhenPlantIdZero_ShouldFail()
    {
        var command = new CreateMachineCommand(new CreateMachineDto
        {
            BranchId = 1,
            PlantId = 0,
            MachineTypeId = 1,
            StatusId = 1,
            MachineCode = "PRS-01",
            MachineName = "Extrusion Press"
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PlantId"));
    }
}
