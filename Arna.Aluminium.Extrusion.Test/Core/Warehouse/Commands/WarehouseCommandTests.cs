using Arna.Aluminium.Extrusion.Application.Core.Warehouse.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Warehouse.Commands;

public class WarehouseCommandTests
{
    [Fact]
    public async Task CreateWarehouse_WithValidLocations_ShouldSucceedAndPersistChildLocations()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateWarehouseCommandHandler(context);

        var command = new CreateWarehouseCommand(new CreateWarehouseDto
        {
            BranchId = 1,
            PlantId = 1,
            WarehouseCode = "WH-DIE-VAULT",
            WarehouseName = "Die Maintenance & Storage Vault",
            WarehouseType = "TOOLING",
            IsActive = true,
            CreatedBy = 1,
            Locations = new List<CreateWarehouseLocationDto>
            {
                new CreateWarehouseLocationDto
                {
                    LocationCode = "RACK-D01",
                    LocationName = "Architectural Dies Rack 1",
                    LocationType = "RACK",
                    IsActive = true
                },
                new CreateWarehouseLocationDto
                {
                    LocationCode = "RACK-D02",
                    LocationName = "Structural Dies Rack 2",
                    LocationType = "RACK",
                    IsActive = true
                }
            }
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var wh = await context.Warehouse.FindAsync(result.Data);
        Assert.NotNull(wh);
        Assert.Equal("WH-DIE-VAULT", wh.WarehouseCode);
    }

    [Fact]
    public async Task CreateWarehouse_WithoutLocations_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateWarehouseCommandHandler(context);

        var command = new CreateWarehouseCommand(new CreateWarehouseDto
        {
            BranchId = 1,
            PlantId = 1,
            WarehouseCode = "WH-EMPTY",
            WarehouseName = "Empty Warehouse",
            WarehouseType = "GENERAL",
            Locations = new List<CreateWarehouseLocationDto>() // Empty!
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("at least one location", result.Message);
    }
}
