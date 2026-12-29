using Arna.Aluminium.Extrusion.Application.Core.Alloy.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Alloy.Queries;

public class AlloyQueryTests
{
    [Fact]
    public async Task GetAllAlloysQuery_ShouldFilterByBranch()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.Alloy.AddRange(
            new Domain.Entities.Core.Alloy { BranchId = 1, AlloyCode = "A1", AlloyName = "Alloy 1", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.Alloy { BranchId = 2, AlloyCode = "A2", AlloyName = "Alloy 2", IsActive = true, IsDelete = false }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllAlloysQueryHandler(context);
        var result = await handler.Handle(new GetAllAlloysQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.All(result, a => Assert.Equal(1, a.BranchId));
    }

    [Fact]
    public async Task GetAllAlloysQuery_ShouldExcludeSoftDeletedAlloys()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.Alloy.AddRange(
            new Domain.Entities.Core.Alloy { BranchId = 1, AlloyCode = "ACT1", AlloyName = "Active Alloy", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.Alloy { BranchId = 1, AlloyCode = "DEL1", AlloyName = "Deleted Alloy", IsActive = true, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllAlloysQueryHandler(context);
        var result = await handler.Handle(new GetAllAlloysQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Contains(result, a => a.AlloyCode == "ACT1");
        Assert.DoesNotContain(result, a => a.AlloyCode == "DEL1");
    }

    [Fact]
    public async Task GetAlloyByIdQuery_WhenFound_ShouldReturnAlloyDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var entity = new Domain.Entities.Core.Alloy
        {
            BranchId = 1,
            AlloyCode = "6063-T6",
            AlloyName = "Architectural 6063",
            StandardName = "ASTM B221",
            IsActive = true,
            IsDelete = false
        };
        context.Alloy.Add(entity);
        await context.SaveChangesAsync();

        var handler = new GetAlloyByIdQueryHandler(context);
        var result = await handler.Handle(new GetAlloyByIdQuery(entity.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(entity.Id, result.Id);
        Assert.Equal("6063-T6", result.AlloyCode);
        Assert.Equal("Architectural 6063", result.AlloyName);
        Assert.Equal(1, result.BranchId);
    }

    [Fact]
    public async Task GetAlloyByIdQuery_WhenNotFoundOrDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var entity = new Domain.Entities.Core.Alloy
        {
            BranchId = 1,
            AlloyCode = "DEL-ALLOY",
            AlloyName = "Deleted Alloy",
            IsActive = true,
            IsDelete = true
        };
        context.Alloy.Add(entity);
        await context.SaveChangesAsync();

        var handler = new GetAlloyByIdQueryHandler(context);
        var resultNotFound = await handler.Handle(new GetAlloyByIdQuery(9999), CancellationToken.None);
        var resultDeleted = await handler.Handle(new GetAlloyByIdQuery(entity.Id), CancellationToken.None);

        Assert.Null(resultNotFound);
        Assert.Null(resultDeleted);
    }
}
