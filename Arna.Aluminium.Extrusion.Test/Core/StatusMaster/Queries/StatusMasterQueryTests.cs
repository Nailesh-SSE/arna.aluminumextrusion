using Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.StatusMaster.Queries;

public class StatusMasterQueryTests
{
    [Fact]
    public async Task GetAllStatusMastersQuery_ShouldReturnStatuses()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllStatusMastersQueryHandler(context);

        var result = await handler.Handle(new GetAllStatusMastersQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, s => s.StatusCode == "ACTIVE" && s.StatusGroup == "ROUTE");
    }

    [Fact]
    public async Task GetStatusMastersByGroupQuery_ShouldFilterStrictlyByGroup()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetStatusMastersByGroupQueryHandler(context);

        var result = await handler.Handle(new GetStatusMastersByGroupQuery("ROUTE", 1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.All(result, s => Assert.Equal("ROUTE", s.StatusGroup));
    }

    [Fact]
    public async Task GetStatusMastersByGroupQuery_ShouldFilterByBranchAndDeduplicateWhenUnscoped()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.StatusMaster.AddRange(
            new Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster
            {
                BranchId = 1,
                StatusGroup = "SALES_ORDER",
                StatusCode = "DRAFT",
                StatusName = "Draft",
                IsActive = true,
                IsDelete = false,
                UpdatedBy = 1,
                UpdatedOn = System.DateTime.Now
            },
            new Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster
            {
                BranchId = 2,
                StatusGroup = "SALES_ORDER",
                StatusCode = "DRAFT",
                StatusName = "Draft",
                IsActive = true,
                IsDelete = false,
                UpdatedBy = 1,
                UpdatedOn = System.DateTime.Now
            },
            new Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster
            {
                BranchId = 2,
                StatusGroup = "SALES_ORDER",
                StatusCode = "CONFIRMED",
                StatusName = "Confirmed",
                IsActive = true,
                IsDelete = false,
                UpdatedBy = 1,
                UpdatedOn = System.DateTime.Now
            });
        await context.SaveChangesAsync();

        var handler = new GetStatusMastersByGroupQueryHandler(context);

        var branch2Result = await handler.Handle(new GetStatusMastersByGroupQuery("SALES_ORDER", 2), CancellationToken.None);
        Assert.Equal(2, branch2Result.Count);
        Assert.All(branch2Result, s => Assert.Equal(2, s.BranchId));

        var unscopedResult = await handler.Handle(new GetStatusMastersByGroupQuery("SALES_ORDER", 0), CancellationToken.None);
        Assert.Equal(2, unscopedResult.Count);
        Assert.Single(unscopedResult, s => s.StatusCode == "DRAFT");
        Assert.Single(unscopedResult, s => s.StatusCode == "CONFIRMED");
    }
}
