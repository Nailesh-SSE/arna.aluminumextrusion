using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.ProductionQualityCheck.Commands;

public class ProductionQualityCheckCommandTests
{
    [Fact]
    public async Task SaveAndComplete_InValidScope_ShouldSucceedAndSeparateFromInwardQualityCheck()
    {
        await using var ctx = DownstreamTestDb.Create("PQC_CMD");
        ctx.QualityCheck.Add(new QualityCheck
        {
            Id = 1, BranchId = DownstreamTestDb.Branch1Id, PlantId = DownstreamTestDb.Plant1Id,
            CheckNo = "INW-001", CheckType = "INWARD_MATERIAL", StatusId = 1,
            CheckDate = DateTime.UtcNow, IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var save = await new SaveProductionQualityCheckCommandHandler(ctx).Handle(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto
            {
                SubjectType = "AGEING", ProductionBatchId = 10, InspectedQuantity = 50, InspectedWeight = 200
            }, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(save.IsSuccess);
        Assert.Equal(1, await ctx.ProductionQualityCheck.CountAsync());
        Assert.Equal(1, await ctx.QualityCheck.CountAsync());

        var complete = await new CompleteProductionQualityCheckCommandHandler(ctx).Handle(
            new CompleteProductionQualityCheckCommand(new CompleteProductionQualityCheckDto
            {
                QualityCheckId = save.Data, OverallResult = "PASS", Remarks = "Approved"
            }, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(complete.IsSuccess);
    }

    [Fact]
    public async Task Save_WithInactiveBranchOrPlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PQC_CMD");
        var resBranch = await new SaveProductionQualityCheckCommandHandler(ctx).Handle(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto
            {
                SubjectType = "AGEING", ProductionBatchId = 1, InspectedQuantity = 10, InspectedWeight = 40
            }, DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(resBranch.IsSuccess);

        var resPlant = await new SaveProductionQualityCheckCommandHandler(ctx).Handle(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto
            {
                SubjectType = "AGEING", ProductionBatchId = 1, InspectedQuantity = 10, InspectedWeight = 40
            }, DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(resPlant.IsSuccess);
    }

    [Fact]
    public async Task Complete_WhenCrossScopeOrNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PQC_CMD");
        var save = await new SaveProductionQualityCheckCommandHandler(ctx).Handle(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto
            {
                SubjectType = "FINISH", ProductionBatchId = 20, InspectedQuantity = 10, InspectedWeight = 50
            }, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(save.IsSuccess);

        var cross = await new CompleteProductionQualityCheckCommandHandler(ctx).Handle(
            new CompleteProductionQualityCheckCommand(new CompleteProductionQualityCheckDto
            {
                QualityCheckId = save.Data, OverallResult = "PASS"
            }, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(cross.IsSuccess);

        var missing = await new CompleteProductionQualityCheckCommandHandler(ctx).Handle(
            new CompleteProductionQualityCheckCommand(new CompleteProductionQualityCheckDto
            {
                QualityCheckId = 999999, OverallResult = "PASS"
            }, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(missing.IsSuccess);
    }
}
