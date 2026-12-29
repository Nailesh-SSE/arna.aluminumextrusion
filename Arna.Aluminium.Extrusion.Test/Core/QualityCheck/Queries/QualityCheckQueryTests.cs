using Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.InwardQualityCheck.Queries;

public class QualityCheckQueryTests
{
    [Fact]
    public async Task GetAllQualityChecks_ShouldFilterByBranchAndPlant_AndExcludeDeleted()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        ctx.QualityCheck.AddRange(
            new Domain.Entities.Core.QualityCheck { Id = 1, BranchId = 1, PlantId = 1, CheckNo = "QC-1", CheckType = "INWARD_MATERIAL", StatusId = 1, CheckDate = DateTime.UtcNow, IsActive = true, IsDelete = false },
            new Domain.Entities.Core.QualityCheck { Id = 2, BranchId = 2, PlantId = 2, CheckNo = "QC-2", CheckType = "INWARD_MATERIAL", StatusId = 1, CheckDate = DateTime.UtcNow, IsActive = true, IsDelete = false },
            new Domain.Entities.Core.QualityCheck { Id = 3, BranchId = 1, PlantId = 1, CheckNo = "QC-DEL", CheckType = "INWARD_MATERIAL", StatusId = 1, CheckDate = DateTime.UtcNow, IsActive = false, IsDelete = true });
        await ctx.SaveChangesAsync();

        var list = await new GetAllQualityChecksQueryHandler(ctx).Handle(new GetAllQualityChecksQuery(BranchId: 1, PlantId: 1), CancellationToken.None);
        Assert.Single(list);
        Assert.Equal("QC-1", list[0].CheckNo);
    }

    [Fact]
    public async Task GetAllQualityChecks_WhenNoMatches_ReturnsEmpty()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var list = await new GetAllQualityChecksQueryHandler(ctx).Handle(new GetAllQualityChecksQuery(BranchId: 99, PlantId: 99), CancellationToken.None);
        Assert.Empty(list);
    }
}
