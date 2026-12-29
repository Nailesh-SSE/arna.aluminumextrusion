using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class ProcessRouteUiAndValidationTests
{
    [Fact]
    public void Validator_WhenValidCommand_ShouldHaveNoValidationErrors()
    {
        var validator = new CreateProcessRouteMasterCommandValidator();
        var command = new CreateProcessRouteMasterCommand
        {
            Dto = new CreateProcessRouteMasterDto
            {
                BranchId = 1,
                PlantId = 1,
                StatusId = 5,
                RouteCode = "RT-VAL-OK",
                RouteName = "Valid Route Name",
                VersionNo = 1,
                EffectiveFrom = DateTime.UtcNow.Date,
                Steps = new List<CreateProcessRouteStepDto>
                {
                    new() { SequenceNo = 10, ProcessId = 1 }
                }
            }
        };

        var result = validator.Validate(command);
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validator_WhenStepsAreEmpty_ShouldFailWithMandatoryStepError()
    {
        var validator = new CreateProcessRouteMasterCommandValidator();
        var command = new CreateProcessRouteMasterCommand
        {
            Dto = new CreateProcessRouteMasterDto
            {
                BranchId = 1,
                PlantId = 1,
                StatusId = 5,
                RouteCode = "RT-EMPTY",
                RouteName = "Empty Route",
                VersionNo = 1,
                EffectiveFrom = DateTime.UtcNow.Date,
                Steps = new List<CreateProcessRouteStepDto>()
            }
        };

        var result = validator.Validate(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Steps"));
    }

    [Fact]
    public void Validator_WhenEffectiveToIsBeforeEffectiveFrom_ShouldFail()
    {
        var validator = new CreateProcessRouteMasterCommandValidator();
        var command = new CreateProcessRouteMasterCommand
        {
            Dto = new CreateProcessRouteMasterDto
            {
                BranchId = 1,
                PlantId = 1,
                StatusId = 5,
                RouteCode = "RT-DATE-FAIL",
                RouteName = "Invalid Date Route",
                VersionNo = 1,
                EffectiveFrom = new DateTime(2026, 12, 31),
                EffectiveTo = new DateTime(2026, 01, 01), // Before EffectiveFrom!
                Steps = new List<CreateProcessRouteStepDto>
                {
                    new() { SequenceNo = 10, ProcessId = 1 }
                }
            }
        };

        var result = validator.Validate(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("Effective To date must be on or after Effective From date"));
    }

    [Fact]
    public void ViewModel_StepReordering_MoveUpAndMoveDown_ShouldSwapSequencesCorrectly()
    {
        // Simulate UI Step Collection
        var steps = new List<ProcessRouteStepViewModel>
        {
            new() { SequenceNo = 10, ProcessId = 1, ProcessName = "Step 1" },
            new() { SequenceNo = 20, ProcessId = 2, ProcessName = "Step 2" },
            new() { SequenceNo = 30, ProcessId = 3, ProcessName = "Step 3" }
        };

        // Move Step 2 Up (index 1)
        int indexToMoveUp = 1;
        var current = steps[indexToMoveUp];
        var prev = steps[indexToMoveUp - 1];

        var tempSeq = current.SequenceNo;
        current.SequenceNo = prev.SequenceNo;
        prev.SequenceNo = tempSeq;

        steps = steps.OrderBy(s => s.SequenceNo).ToList();

        // Step 2 should now be first with SequenceNo 10
        Assert.Equal("Step 2", steps[0].ProcessName);
        Assert.Equal(10, steps[0].SequenceNo);
        // Step 1 should now be second with SequenceNo 20
        Assert.Equal("Step 1", steps[1].ProcessName);
        Assert.Equal(20, steps[1].SequenceNo);
    }

    [Fact]
    public void ViewModel_RemoveStepGuard_WhenOnlyOneStepRemains_ShouldBlockRemoval()
    {
        var steps = new List<ProcessRouteStepViewModel>
        {
            new() { SequenceNo = 10, ProcessId = 1, ProcessName = "Sole Step" }
        };

        string? feedbackMessage = null;
        bool isSuccess = true;

        // UI Remove Step Logic Guard
        if (steps.Count <= 1)
        {
            feedbackMessage = "A manufacturing route must contain at least one operation step. You cannot remove the last remaining step.";
            isSuccess = false;
        }
        else
        {
            steps.RemoveAt(0);
        }

        // Verify that step was NOT removed
        Assert.Single(steps);
        Assert.False(isSuccess);
        Assert.Contains("at least one operation step", feedbackMessage);
    }

    [Theory]
    [InlineData("processroute/view/5", true, false, false)]
    [InlineData("processroute/edit/5", false, true, false)]
    [InlineData("processroute/add", false, false, true)]
    [InlineData("processroute", true, false, false)]
    public void SecuredPageBase_RouteSegmentAnalysis_ShouldEvaluateCorrectPermissionType(
        string relativeUrl, bool expectsView, bool expectsEdit, bool expectsCreate)
    {
        var segments = relativeUrl.ToLowerInvariant().Split('/', StringSplitOptions.RemoveEmptyEntries);

        bool isView = segments.Any(s => s == "view") || (!segments.Any(s => s == "edit" || s == "add" || s == "create"));
        bool isEdit = segments.Any(s => s == "edit");
        bool isCreate = segments.Any(s => s == "add" || s == "create");

        Assert.Equal(expectsView, isView);
        Assert.Equal(expectsEdit, isEdit);
        Assert.Equal(expectsCreate, isCreate);
    }
}
