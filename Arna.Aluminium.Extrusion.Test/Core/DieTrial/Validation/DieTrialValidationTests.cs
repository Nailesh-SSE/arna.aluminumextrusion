using Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.DieTrial.Validation;

public class DieTrialValidationTests
{
    private readonly CreateDieTrialCommandValidator _createValidator = new();
    private readonly UpdateDieTrialCommandValidator _updateValidator = new();
    private readonly DeleteDieTrialCommandValidator _deleteValidator = new();

    [Fact]
    public void CreateDieTrialValidator_WhenValid_ShouldPass()
    {
        var command = new CreateDieTrialCommand(new CreateDieTrialDto
        {
            BranchId = 1,
            PlantId = 1,
            TrialNo = "TR-2026-VAL",
            DiePreparationId = 1,
            TechnicalFeasibilityReviewId = 1,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = 1
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateDieTrialValidator_WhenRequiredMissing_ShouldFail()
    {
        var command = new CreateDieTrialCommand(new CreateDieTrialDto
        {
            BranchId = 0,
            PlantId = 0,
            TrialNo = "",
            DiePreparationId = 0,
            TechnicalFeasibilityReviewId = -1,
            PerformedByUserId = 0,
            ResultStatusId = 0
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PlantId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("TrialNo"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("DiePreparationId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("TechnicalFeasibilityReviewId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PerformedByUserId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ResultStatusId"));
    }

    [Fact]
    public void DeleteDieTrialValidator_WhenIdZero_ShouldFail()
    {
        var command = new DeleteDieTrialCommand(0);
        var result = _deleteValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
