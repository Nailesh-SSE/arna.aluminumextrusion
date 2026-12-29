using Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WarehouseLocation.Queries;

public class WarehouseLocationQueryTests
{
    [Fact]
    public async Task GetAllWarehouseLocationsQuery_ShouldReturnLocations()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllWarehouseLocationsQueryHandler(context);

        var result = await handler.Handle(new GetAllWarehouseLocationsQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, l => l.LocationCode == "BAY-A1");
    }

    [Fact]
    public async Task GetWarehouseLocationsByWarehouseQuery_ShouldFilterByWarehouseId()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetWarehouseLocationsByWarehouseQueryHandler(context);

        var result = await handler.Handle(new GetWarehouseLocationsByWarehouseQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.All(result, l => Assert.Equal(1, l.WarehouseId));
    }
}
