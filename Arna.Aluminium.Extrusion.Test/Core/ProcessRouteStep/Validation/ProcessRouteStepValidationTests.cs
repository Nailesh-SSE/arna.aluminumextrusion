using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ProcessRouteStep.Validation;

public class ProcessRouteStepValidationTests
{
    private readonly CreateProcessRouteStepCommandValidator _validator = new();

    [Fact]
    public void CreateProcessRouteStepValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateProcessRouteStepCommand(new CreateProcessRouteStepDto
        {
            ProcessRouteMasterId = 1,
            SequenceNo = 40,
            ProcessId = 3,
            MachineTypeId = 1,
            IsMandatory = true,
            IsQualityGate = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateProcessRouteStepValidator_WhenSequenceNoZero_ShouldFail()
    {
        var command = new CreateProcessRouteStepCommand(new CreateProcessRouteStepDto
        {
            ProcessRouteMasterId = 1,
            SequenceNo = 0, // Invalid!
            ProcessId = 1
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("SequenceNo"));
    }

    [Fact]
    public void CreateProcessRouteStepValidator_WhenProcessIdZero_ShouldFail()
    {
        var command = new CreateProcessRouteStepCommand(new CreateProcessRouteStepDto
        {
            ProcessRouteMasterId = 1,
            SequenceNo = 10,
            ProcessId = 0 // Invalid!
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ProcessId"));
    }
}
