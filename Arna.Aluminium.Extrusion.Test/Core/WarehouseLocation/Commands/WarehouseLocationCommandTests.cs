using Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WarehouseLocation.Commands;

public class WarehouseLocationCommandTests
{
    [Fact]
    public async Task CreateWarehouseLocation_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateWarehouseLocationCommandHandler(context);

        var command = new CreateWarehouseLocationCommand(new CreateWarehouseLocationDto
        {
            WarehouseId = 1,
            LocationCode = "BAY-B2",
            LocationName = "Alloy 6082 Log Staging Bay B2",
            LocationType = "BAY",
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var loc = await context.WarehouseLocation.FindAsync(result.Data);
        Assert.NotNull(loc);
        Assert.Equal("BAY-B2", loc.LocationCode);
        Assert.Equal(1, loc.WarehouseId);
    }

    [Fact]
    public async Task CreateWarehouseLocation_WithDuplicateCodeInSameWarehouse_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateWarehouseLocationCommandHandler(context);

        var command = new CreateWarehouseLocationCommand(new CreateWarehouseLocationDto
        {
            WarehouseId = 1,
            LocationCode = "BAY-A1", // Already seeded in warehouse 1
            LocationName = "Duplicate Bay"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
