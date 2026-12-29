using Arna.Aluminium.Extrusion.Application.Common.Mappings.HeatTreatmentAndAgeing;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatch.Commands;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlan.Commands;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlan.Queries;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Queries;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;

namespace Arna.Aluminium.Extrusion.Test.Core.Modules8To13;

public class Module09HeatTreatmentAndAgeingTests
{
    private static ApplicationDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"M09_{Guid.NewGuid():N}")
            .Options;
        var ctx = new ApplicationDbContext(opts);
        ctx.Company.AddRange(
            new Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company { Id = 10, CompanyCode = "HO1", CompanyName = "HO 1", IsActive = true, IsDelete = false },
            new Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company { Id = 20, CompanyCode = "HO2", CompanyName = "HO 2", IsActive = true, IsDelete = false });
        ctx.Branch.AddRange(
            new BranchEntity { Id = 1, CompanyId = 10, Name = "Co1", IsActive = true, IsDelete = false },
            new BranchEntity { Id = 2, CompanyId = 20, Name = "Co2", IsActive = true, IsDelete = false });
        ctx.Plant.AddRange(
            new PlantEntity { Id = 1, BranchId = 1, PlantCode = "P1", PlantName = "Plant 1", IsActive = true, IsDelete = false },
            new PlantEntity { Id = 2, BranchId = 2, PlantCode = "P2", PlantName = "Plant 2", IsActive = true, IsDelete = false });
        ctx.SaveChanges();
        return ctx;
    }

    [Fact]
    public async Task AgeingPlan_And_Batch_Blocks_Furnace_Time_Overlap()
    {
        await using var ctx = CreateDb();
        ctx.WIPBatch.Add(new WIPBatch
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, WIPBatchNo = "WIP-A1",
            ProductionBatchId = 1, ProductionOperationId = 1, ProcessId = 1, Quantity = 50, UomId = 1, Weight = 250,
            StatusId = 1, ReceivedDateTime = DateTime.UtcNow, IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var planRes = await new CreateAgeingPlanCommandHandler(ctx).Handle(new CreateAgeingPlanCommand(
            new CreateAgeingPlanDto
            {
                AgeingType = "ARTIFICIAL", TargetTemperature = 185, SoakTimeMinutes = 360,
                Items = [new CreateAgeingPlanItemDto { SourceWIPBatchId = 1, PlannedQuantity = 50, PlannedWeight = 250 }]
            }, 1, 1, 1), CancellationToken.None);
        Assert.True(planRes.IsSuccess);

        var planItemId = (await ctx.AgeingPlanItem.FirstAsync()).Id;
        var start = DateTime.UtcNow;
        var end = start.AddHours(6);

        var b1 = await new CreateAgeingBatchCommandHandler(ctx).Handle(new CreateAgeingBatchCommand(
            new CreateAgeingBatchDto
            {
                AgeingPlanId = planRes.Data, FurnaceId = 99, StartTime = start, EndTime = end,
                Items = [new CreateAgeingBatchItemDto { AgeingPlanItemId = planItemId, ChargeQuantity = 25, ChargeWeight = 125 }]
            }, 1, 1, 1), CancellationToken.None);
        Assert.True(b1.IsSuccess);

        // Overlapping window on the same furnace must fail
        var bOverlap = await new CreateAgeingBatchCommandHandler(ctx).Handle(new CreateAgeingBatchCommand(
            new CreateAgeingBatchDto
            {
                AgeingPlanId = planRes.Data, FurnaceId = 99, StartTime = start.AddHours(2), EndTime = end.AddHours(2),
                Items = [new CreateAgeingBatchItemDto { AgeingPlanItemId = planItemId, ChargeQuantity = 25, ChargeWeight = 125 }]
            }, 1, 1, 1), CancellationToken.None);
        Assert.False(bOverlap.IsSuccess);
        Assert.Contains("already scheduled", bOverlap.Message);
    }

    [Fact]
    public async Task AgeingTemperatureLog_FullCrud_And_Validator()
    {
        await using var ctx = CreateDb();
        var bad = new CreateAgeingTemperatureLogCommandValidator().Validate(
            new CreateAgeingTemperatureLogCommand(new AgeingTemperatureLogRecordDto { AgeingBatchId = 0, Temperature = -10 }, 1, 1, 1));
        Assert.False(bad.IsValid);

        var c = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(new AgeingTemperatureLogRecordDto
            {
                AgeingBatchId = 1, ZoneNo = 1, Temperature = 185.5m, TargetTemperature = 185m, RecordedAt = DateTime.UtcNow
            }, 1, 1, 1), CancellationToken.None);
        Assert.True(c.IsSuccess);

        var all = await new GetAllAgeingTemperatureLogRecordsQueryHandler(ctx)
            .Handle(new GetAllAgeingTemperatureLogRecordsQuery(1, 1, 10), CancellationToken.None);
        Assert.Single(all);
        Assert.Equal(185.5m, all[0].Temperature);

        // Cross-scope list returns empty
        var other = await new GetAllAgeingTemperatureLogRecordsQueryHandler(ctx)
            .Handle(new GetAllAgeingTemperatureLogRecordsQuery(2, 2, 20), CancellationToken.None);
        Assert.Empty(other);

        // Delete
        var del = await new DeleteAgeingTemperatureLogCommandHandler(ctx)
            .Handle(new DeleteAgeingTemperatureLogCommand(c.Data, 1, 1, 1), CancellationToken.None);
        Assert.True(del.IsSuccess);

        var plan = new AgeingPlan { Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, PlanNo = "AGP-1", AgeingType = "ARTIFICIAL", IsActive = true };
        Assert.Equal("AGP-1", plan.ToDto().PlanNo);
    }
}
