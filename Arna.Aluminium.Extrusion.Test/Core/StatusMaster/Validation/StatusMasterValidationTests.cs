using Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.StatusMaster.Validation;

public class StatusMasterValidationTests
{
    private readonly CreateStatusMasterCommandValidator _validator = new();

    [Fact]
    public void CreateStatusMasterValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateStatusMasterCommand(new CreateStatusMasterDto
        {
            BranchId = 1,
            StatusCode = "QC_APPROVED",
            StatusName = "Quality Control Approved",
            StatusGroup = "ExtrusionProduction",
            Description = "Extrusion profile bundle passed visual and dimensional QA",
            IsActive = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateStatusMasterValidator_WhenStatusCodeEmpty_ShouldFail()
    {
        var command = new CreateStatusMasterCommand(new CreateStatusMasterDto
        {
            BranchId = 1,
            StatusCode = "",
            StatusName = "Approved",
            StatusGroup = "ExtrusionProduction"
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("StatusCode"));
    }

    [Fact]
    public void CreateStatusMasterValidator_WhenStatusGroupEmpty_ShouldFail()
    {
        var command = new CreateStatusMasterCommand(new CreateStatusMasterDto
        {
            BranchId = 1,
            StatusCode = "QC_APP",
            StatusName = "Approved",
            StatusGroup = ""
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("StatusGroup"));
    }
}
