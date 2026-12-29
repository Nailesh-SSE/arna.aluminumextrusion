using Arna.Aluminium.Extrusion.Application.Core.Uom.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Uom.Validation;

public class UomValidationTests
{
    private readonly CreateUomCommandValidator _validator = new();

    [Fact]
    public void CreateUomValidator_WhenValidExtrusionUom_ShouldPassValidation()
    {
        var command = new CreateUomCommand(new CreateUomDto
        {
            BranchId = 1,
            UomCode = "MTR",
            UomName = "Meter (Extrusion Length)",
            UomCategory = "Length",
            ConversionFactorToBase = 1.0m,
            IsBaseUnit = true,
            IsActive = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateUomValidator_WhenUomCodeEmpty_ShouldFail()
    {
        var command = new CreateUomCommand(new CreateUomDto
        {
            BranchId = 1,
            UomCode = "",
            UomName = "Meter",
            UomCategory = "Length",
            ConversionFactorToBase = 1.0m
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("UomCode"));
    }

    [Fact]
    public void CreateUomValidator_WhenConversionFactorZeroOrNegative_ShouldFail()
    {
        var command = new CreateUomCommand(new CreateUomDto
        {
            BranchId = 1,
            UomCode = "MTR",
            UomName = "Meter",
            UomCategory = "Length",
            ConversionFactorToBase = 0 // Invalid!
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ConversionFactorToBase"));
    }
}
