using Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MachineProcessMapping.Validation;

public class MachineProcessMappingValidationTests
{
    private readonly CreateMachineProcessMappingCommandValidator _validator = new();

    [Fact]
    public void CreateMachineProcessMappingValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateMachineProcessMappingCommand(new CreateMachineProcessMappingDto
        {
            BranchId = 1,
            MachineId = 1,
            ProcessId = 1,
            IsDefaultProcess = true,
            IsActive = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateMachineProcessMappingValidator_WhenMachineIdZero_ShouldFail()
    {
        var command = new CreateMachineProcessMappingCommand(new CreateMachineProcessMappingDto
        {
            BranchId = 1,
            MachineId = 0,
            ProcessId = 1
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("MachineId"));
    }

    [Fact]
    public void CreateMachineProcessMappingValidator_WhenProcessIdZero_ShouldFail()
    {
        var command = new CreateMachineProcessMappingCommand(new CreateMachineProcessMappingDto
        {
            BranchId = 1,
            MachineId = 1,
            ProcessId = 0
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ProcessId"));
    }
}
