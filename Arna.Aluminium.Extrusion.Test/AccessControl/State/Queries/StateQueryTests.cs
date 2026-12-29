using Arna.Aluminium.Extrusion.Application.AccessControl.State.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.State.Queries;

public class StateQueryTests
{
    [Fact]
    public async Task GetAllStatesQuery_ShouldReturnActiveStatesForBranch()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllStatesQueryHandler(context);

        var result = await handler.Handle(new GetAllStatesQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, s => s.StateCode == "24" && s.StateName == "Gujarat");
    }

    [Fact]
    public async Task GetStateByIdQuery_WhenFound_ShouldReturnCorrectState()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetStateByIdQueryHandler(context);

        var result = await handler.Handle(new GetStateByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("24", result.StateCode);
        Assert.Equal("Gujarat", result.StateName);
    }
}
