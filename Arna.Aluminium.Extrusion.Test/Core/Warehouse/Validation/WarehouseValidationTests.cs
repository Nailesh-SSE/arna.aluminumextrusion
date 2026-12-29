using Arna.Aluminium.Extrusion.Application.Core.Warehouse.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Warehouse.Validation;

public class WarehouseValidationTests
{
    private readonly CreateWarehouseCommandValidator _validator = new();

    [Fact]
    public void CreateWarehouseValidator_WhenValidBilletYard_ShouldPassValidation()
    {
        var command = new CreateWarehouseCommand(new CreateWarehouseDto
        {
            BranchId = 1,
            PlantId = 1,
            WarehouseCode = "WH-DIE-SHOP",
            WarehouseName = "Extrusion Die & Tooling Warehouse",
            WarehouseType = "DieStorage",
            IsActive = true,
            Locations = new List<CreateWarehouseLocationDto>
            {
                new CreateWarehouseLocationDto
                {
                    LocationCode = "LOC-DIE-BAY-01",
                    LocationName = "Die Nest Rack 1",
                    IsActive = true
                }
            }
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateWarehouseValidator_WhenWarehouseCodeEmpty_ShouldFail()
    {
        var command = new CreateWarehouseCommand(new CreateWarehouseDto
        {
            BranchId = 1,
            PlantId = 1,
            WarehouseCode = "",
            WarehouseName = "Die Storage",
            WarehouseType = "DieStorage",
            Locations = new List<CreateWarehouseLocationDto>
            {
                new CreateWarehouseLocationDto { LocationCode = "LOC-01" }
            }
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("WarehouseCode"));
    }

    [Fact]
    public void CreateWarehouseValidator_WhenLocationsEmpty_ShouldFail()
    {
        var command = new CreateWarehouseCommand(new CreateWarehouseDto
        {
            BranchId = 1,
            PlantId = 1,
            WarehouseCode = "WH-EMPTY",
            WarehouseName = "Empty Warehouse",
            WarehouseType = "General",
            Locations = new List<CreateWarehouseLocationDto>() // Empty locations!
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Locations"));
    }
}
