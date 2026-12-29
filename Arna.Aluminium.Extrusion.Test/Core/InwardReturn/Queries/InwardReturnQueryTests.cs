using Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.InwardReturn.Queries;

public class InwardReturnQueryTests
{
    [Fact]
    public async Task GetAllInwardReturns_ShouldFilterByBranchAndPlant_AndExcludeDeleted()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        ctx.InwardReturn.AddRange(
            new Domain.Entities.Core.InwardReturn { Id = 1, BranchId = 1, PlantId = 1, ReturnNo = "RET-1", ReturnType = "REJECTION", StatusId = 1, ReturnDate = DateTime.UtcNow, IsActive = true, IsDelete = false },
            new Domain.Entities.Core.InwardReturn { Id = 2, BranchId = 2, PlantId = 2, ReturnNo = "RET-2", ReturnType = "REJECTION", StatusId = 1, ReturnDate = DateTime.UtcNow, IsActive = true, IsDelete = false },
            new Domain.Entities.Core.InwardReturn { Id = 3, BranchId = 1, PlantId = 1, ReturnNo = "RET-DEL", ReturnType = "REJECTION", StatusId = 1, ReturnDate = DateTime.UtcNow, IsActive = false, IsDelete = true });
        await ctx.SaveChangesAsync();

        var list = await new GetAllInwardReturnsQueryHandler(ctx).Handle(new GetAllInwardReturnsQuery(BranchId: 1, PlantId: 1), CancellationToken.None);
        Assert.Single(list);
        Assert.Equal("RET-1", list[0].ReturnNo);
    }

    [Fact]
    public async Task GetAllInwardReturns_WhenNoMatches_ReturnsEmpty()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var list = await new GetAllInwardReturnsQueryHandler(ctx).Handle(new GetAllInwardReturnsQuery(BranchId: 99, PlantId: 99), CancellationToken.None);
        Assert.Empty(list);
    }
}
