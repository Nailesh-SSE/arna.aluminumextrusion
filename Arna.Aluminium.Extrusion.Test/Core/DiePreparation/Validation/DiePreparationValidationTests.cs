using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.DiePreparation.Validation;

public class DiePreparationValidationTests
{
    private readonly CreateDiePreparationCommandValidator _createValidator = new();
    private readonly UpdateDiePreparationCommandValidator _updateValidator = new();
    private readonly DeleteDiePreparationCommandValidator _deleteValidator = new();

    [Fact]
    public void CreateDiePreparationValidator_WhenValid_ShouldPass()
    {
        var command = new CreateDiePreparationCommand(new CreateDiePreparationDto
        {
            BranchId = 1,
            PlantId = 1,
            DieId = 1,
            PreparationNo = "PREP-2026-VAL",
            PreparedByUserId = 1,
            WorkDescription = "Detailed work description for toolroom preparation",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = 1
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateDiePreparationValidator_WhenRequiredMissing_ShouldFail()
    {
        var command = new CreateDiePreparationCommand(new CreateDiePreparationDto
        {
            BranchId = 0,
            PlantId = 0,
            DieId = 0,
            PreparationNo = "",
            PreparedByUserId = 0,
            WorkDescription = "",
            PreparationType = "",
            StatusId = 0
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PlantId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("DieId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PreparationNo"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PreparedByUserId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("WorkDescription"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PreparationType"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("StatusId"));
    }

    [Fact]
    public void DeleteDiePreparationValidator_WhenIdZero_ShouldFail()
    {
        var command = new DeleteDiePreparationCommand(0);
        var result = _deleteValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
