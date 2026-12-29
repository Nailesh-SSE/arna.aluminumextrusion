using Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WarehouseLocation.Validation;

public class WarehouseLocationValidationTests
{
    private readonly CreateWarehouseLocationCommandValidator _validator = new();

    [Fact]
    public void CreateWarehouseLocationValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateWarehouseLocationCommand(new CreateWarehouseLocationDto
        {
            WarehouseId = 1,
            LocationCode = "LOC-BILLET-BAY-A",
            LocationName = "Aluminium Ingot & Billet Stacking Bay A",
            LocationType = "BilletBay",
            IsActive = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateWarehouseLocationValidator_WhenLocationCodeEmpty_ShouldFail()
    {
        var command = new CreateWarehouseLocationCommand(new CreateWarehouseLocationDto
        {
            WarehouseId = 1,
            LocationCode = "",
            LocationName = "Bay A"
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("LocationCode"));
    }

    [Fact]
    public void CreateWarehouseLocationValidator_WhenWarehouseIdZero_ShouldFail()
    {
        var command = new CreateWarehouseLocationCommand(new CreateWarehouseLocationDto
        {
            WarehouseId = 0,
            LocationCode = "LOC-01"
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("WarehouseId"));
    }
}
