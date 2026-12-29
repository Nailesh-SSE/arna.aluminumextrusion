using Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ReasonCode.Validation;

public class ReasonCodeValidationTests
{
    private readonly CreateReasonCodeCommandValidator _validator = new();

    [Fact]
    public void CreateReasonCodeValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateReasonCodeCommand(new CreateReasonCodeDto
        {
            BranchId = 1,
            ReasonType = "ExtrusionDefect",
            ReasonCode = "RSN-SURF-TEAR",
            ReasonName = "Surface Tearing / Speed Crack",
            Description = "Extrusion speed exceeded billet temperature tolerance causing surface tears",
            IsActive = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateReasonCodeValidator_WhenReasonCodeEmpty_ShouldFail()
    {
        var command = new CreateReasonCodeCommand(new CreateReasonCodeDto
        {
            BranchId = 1,
            ReasonType = "ExtrusionDefect",
            ReasonCode = "",
            ReasonName = "Defect Name"
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ReasonCode"));
    }

    [Fact]
    public void CreateReasonCodeValidator_WhenReasonTypeEmpty_ShouldFail()
    {
        var command = new CreateReasonCodeCommand(new CreateReasonCodeDto
        {
            BranchId = 1,
            ReasonType = "",
            ReasonCode = "RSN-01",
            ReasonName = "Defect Name"
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ReasonType"));
    }
}
