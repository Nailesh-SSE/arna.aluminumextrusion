using Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.TechnicalFeasibilityReview.Validation;

public class TechnicalFeasibilityValidationTests
{
    private readonly CreateTechnicalFeasibilityReviewCommandValidator _createValidator = new();
    private readonly UpdateTechnicalFeasibilityReviewCommandValidator _updateValidator = new();

    [Fact]
    public void CreateTechnicalReview_WhenValid_ShouldPassValidation()
    {
        var command = new CreateTechnicalFeasibilityReviewCommand(new CreateTechnicalFeasibilityReviewDto
        {
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = 1,
            ReviewNo = "TR-2026-001",
            ReviewedByEmployeeId = 1,
            ReviewDate = DateTime.Today,
            StatusId = 10,
            TechnicalReport = "Profile dimensions and wall thickness verified within tolerance.",
            RequiredAlloyId = 1,
            RequiredTemperId = 1,
            RequiredDieId = 1,
            RequiredProcessRouteId = 1
        });

        var result = _createValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateTechnicalReview_WhenRequiredFieldsMissing_ShouldFail()
    {
        var command = new CreateTechnicalFeasibilityReviewCommand(new CreateTechnicalFeasibilityReviewDto
        {
            SalesOrderItemId = 0,
            ReviewNo = "",
            StatusId = 0
        });

        var result = _createValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("SalesOrderItemId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ReviewNo"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("StatusId"));
    }
}
