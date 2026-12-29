using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System;
using System.Collections.Generic;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ProcessRouteMaster.Validation;

public class ProcessRouteMasterValidationTests
{
    private readonly CreateProcessRouteMasterCommandValidator _validator = new();

    [Fact]
    public void CreateRouteValidator_WhenValidExtrusionRoute_ShouldPassValidation()
    {
        var command = new CreateProcessRouteMasterCommand(new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            StatusId = 5,
            RouteCode = "RT-6063-T6-SOLAR",
            RouteName = "Solar Panel Frame 6063-T6 Extrusion Route",
            VersionNo = 1,
            EffectiveFrom = DateTime.UtcNow.Date,
            IsActive = true,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new CreateProcessRouteStepDto { SequenceNo = 10, ProcessId = 1, IsMandatory = true },
                new CreateProcessRouteStepDto { SequenceNo = 20, ProcessId = 2, IsMandatory = true },
                new CreateProcessRouteStepDto { SequenceNo = 30, ProcessId = 3, IsMandatory = true }
            }
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateRouteValidator_WhenVersionNoZeroOrNegative_ShouldFail()
    {
        var command = new CreateProcessRouteMasterCommand(new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            StatusId = 5,
            RouteCode = "RT-FAIL-VER",
            RouteName = "Invalid Version",
            VersionNo = 0, // Invalid! Must be > 0
            Steps = new List<CreateProcessRouteStepDto>
            {
                new CreateProcessRouteStepDto { SequenceNo = 10, ProcessId = 1 }
            }
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("VersionNo"));
    }

    [Fact]
    public void CreateRouteValidator_WhenZeroSteps_ShouldFail()
    {
        var command = new CreateProcessRouteMasterCommand(new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            StatusId = 5,
            RouteCode = "RT-NO-STEPS",
            RouteName = "Zero Steps Route",
            VersionNo = 1,
            Steps = new List<CreateProcessRouteStepDto>() // Empty
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Steps"));
    }

    [Fact]
    public void CreateRouteValidator_WhenEffectiveToBeforeEffectiveFrom_ShouldFail()
    {
        var command = new CreateProcessRouteMasterCommand(new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            StatusId = 5,
            RouteCode = "RT-DATE-FAIL",
            RouteName = "Invalid Dates",
            VersionNo = 1,
            EffectiveFrom = DateTime.UtcNow.Date.AddDays(10),
            EffectiveTo = DateTime.UtcNow.Date, // EffectiveTo < EffectiveFrom
            Steps = new List<CreateProcessRouteStepDto>
            {
                new CreateProcessRouteStepDto { SequenceNo = 10, ProcessId = 1 }
            }
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("Effective To date must be on or after Effective From date"));
    }
}
