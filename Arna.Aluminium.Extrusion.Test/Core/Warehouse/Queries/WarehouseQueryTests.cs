using Arna.Aluminium.Extrusion.Application.Core.Warehouse.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Warehouse.Queries;

public class WarehouseQueryTests
{
    [Fact]
    public async Task GetAllWarehousesQuery_ShouldReturnActiveWarehouses()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllWarehousesQueryHandler(context);

        var result = await handler.Handle(new GetAllWarehousesQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, w => w.WarehouseCode == "WH-BILLET-01");
    }

    [Fact]
    public async Task GetWarehouseByIdQuery_WhenFound_ShouldReturnWarehouseDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetWarehouseByIdQueryHandler(context);

        var result = await handler.Handle(new GetWarehouseByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("WH-BILLET-01", result.WarehouseCode);
    }
}
