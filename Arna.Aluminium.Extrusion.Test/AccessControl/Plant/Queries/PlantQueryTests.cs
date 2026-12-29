using Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Plant.Queries;

public class PlantQueryTests
{
    [Fact]
    public async Task GetAllPlantsQuery_ShouldReturnActivePlantsWithStateInfo()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllPlantsQueryHandler(context);

        var result = await handler.Handle(new GetAllPlantsQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.Count >= 2);
        Assert.Contains(result, p => p.PlantCode == "PLT-01" && p.StateName == "Gujarat");
    }

    [Fact]
    public async Task GetPlantsByBranchQuery_ShouldFilterStrictlyToRequestedBranch()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetPlantsByBranchQueryHandler(context);

        var result = await handler.Handle(new GetPlantsByBranchQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.All(result, p => Assert.Equal(1, p.BranchId));
    }
}
