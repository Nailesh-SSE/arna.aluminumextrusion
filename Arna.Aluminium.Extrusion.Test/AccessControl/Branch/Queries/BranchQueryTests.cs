using Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Branch.Queries;

public class BranchQueryTests
{
    [Fact]
    public async Task GetAllBranchQuery_ShouldReturnActiveBranchesWithState()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllBranchQueryHandler(context);

        var result = await handler.Handle(new GetAllBranchQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, c => c.Name == "Arna Aluminium Extrusions Pvt Ltd");
        Assert.Contains(result, c => c.StateName == "Gujarat");
    }

    [Fact]
    public async Task GetBranchByIdQuery_WhenFound_ShouldReturnCorrectDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetBranchByIdQueryHandler(context);

        var result = await handler.Handle(new GetBranchByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Arna Aluminium Extrusions Pvt Ltd", result.Name);
        Assert.Equal("24AABCA1234F1Z5", result.GSTNo);
    }
}
