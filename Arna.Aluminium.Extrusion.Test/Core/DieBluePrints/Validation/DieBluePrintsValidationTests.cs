using Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.DieBluePrints.Validation;

public class DieBluePrintsValidationTests
{
    private readonly CreateDieBluePrintsCommandValidator _createValidator = new();
    private readonly UpdateDieBluePrintsCommandValidator _updateValidator = new();
    private readonly DeleteDieBluePrintsCommandValidator _deleteValidator = new();

    [Fact]
    public void CreateDieBluePrintsValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateDieBluePrintsCommand(new CreateDieBluePrintsDto
        {
            DevelopmentNo = "DEV-2026-VAL",
            BranchId = 1,
            PlantId = 1,
            TechnicalFeasibilityReviewId = 1,
            ProfileId = 1,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = 1
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateDieBluePrintsValidator_WhenRequiredFieldsMissing_ShouldFail()
    {
        var command = new CreateDieBluePrintsCommand(new CreateDieBluePrintsDto
        {
            DevelopmentNo = "",
            BranchId = 0,
            PlantId = 0,
            TechnicalFeasibilityReviewId = 0,
            ProfileId = 0,
            DevelopmentType = "",
            RequestedByUserId = 0,
            StatusId = 0
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("DevelopmentNo"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PlantId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("TechnicalFeasibilityReviewId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ProfileId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("DevelopmentType"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("RequestedByUserId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("StatusId"));
    }

    [Fact]
    public void DeleteDieBluePrintsValidator_WhenIdZero_ShouldFail()
    {
        var command = new DeleteDieBluePrintsCommand(0);
        var result = _deleteValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }
}
