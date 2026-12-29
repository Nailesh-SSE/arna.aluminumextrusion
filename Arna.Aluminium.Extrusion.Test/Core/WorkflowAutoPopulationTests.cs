using Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Commands;
using Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Queries;
using Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.CuttingLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ExtrusionRun.Queries;
using Arna.Aluminium.Extrusion.Application.Core.JobCard.Commands;
using Arna.Aluminium.Extrusion.Application.Core.JobCard.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class WorkflowAutoPopulationTests
{
    [Fact]
    public async Task JobCardToOutput_ContextQueries_AndPartialConsumption_WorkEndToEnd()
    {
        using var db = await TestDbContextFactory.CreateAsync();

        var draftStatus = new Domain.Entities.Core.StatusMaster { Id = 9001, BranchId = 1, StatusGroup = "MATERIAL_ISSUE", StatusCode = "DRAFT", StatusName = "Draft", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        var issuedStatus = new Domain.Entities.Core.StatusMaster { Id = 9002, BranchId = 1, StatusGroup = "MATERIAL_ISSUE", StatusCode = "ISSUED", StatusName = "Issued", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        var heatStatus = new Domain.Entities.Core.StatusMaster { Id = 9003, BranchId = 1, StatusGroup = "BILLET_HEATING", StatusCode = "HEATING", StatusName = "Heating", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.StatusMaster.AddRange(draftStatus, issuedStatus, heatStatus);

        db.Alloy.Add(new Domain.Entities.Core.Alloy { Id = 9101, BranchId = 1, AlloyCode = "6063", AlloyName = "6063-T5", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        db.ProfileMaster.Add(new Domain.Entities.Core.ProfileMaster { Id = 9201, BranchId = 1, ItemId = 1, ProfileCode = "PF-9201", ProfileName = "Window Frame", AlloyId = 9101, StandardLengthMm = 3600m, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        db.ProductionOrder.Add(new Domain.Entities.Core.ProductionOrder { Id = 9301, BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-9301", StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        db.ProductionOrderItem.Add(new ProductionOrderItem { Id = 9302, ProductionOrderId = 9301, LineNo = 1, ItemId = 1, ProfileId = 9201, AlloyId = 9101, PlannedQuantity = 1000m, UomId = 1, ProcessRouteId = 1, DieId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        db.JobCard.Add(new JobCard { Id = 9401, BranchId = 1, PlantId = 1, ProductionOrderId = 9301, JobCardNo = "JC-9401", StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        db.ProductionOperation.Add(new ProductionOperation { Id = 9501, BranchId = 1, PlantId = 1, ProductionOrderItemId = 9302, SequenceNo = 10, ProcessId = 1, MachineId = 1, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        db.RawMaterialLot.Add(new RawMaterialLot { Id = 9601, BranchId = 1, PlantId = 1, LotNumber = "LOT-9601", ItemId = 1, AlloyId = 9101, HeatNumber = "H-1", SourceType = "PURCHASED", DiameterMm = 178m, CutLengthMm = 650m, ReceivedPieces = 1000m, CurrentPieces = 1000m, ReceivedWeightKg = 1000m, CurrentWeightKg = 1000m, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });

        // 1. Job Card -> Billet context
        await db.SaveChangesAsync();
        var jcCtx = await new GetJobCardBilletContextQueryHandler(db).Handle(new GetJobCardBilletContextQuery(9401), CancellationToken.None);
        Assert.NotNull(jcCtx);
        Assert.Equal("JC-9401", jcCtx!.JobCardNo);
        Assert.Equal("PO-9301", jcCtx.ProductionOrderNo);
        Assert.Equal("6063", jcCtx.AlloyCode);
        Assert.Equal(1000m, jcCtx.PlannedQuantity);
        Assert.Equal(178m, jcCtx.BilletDiameterMm);
        Assert.Null(jcCtx.IssuedMaterialIssueId);
        Assert.Contains("not", jcCtx.PendingMaterialSummary, StringComparison.OrdinalIgnoreCase);

        // 2. DRAFT Material Issue cannot be charged to Furnace
        db.MaterialIssue.Add(new MaterialIssue { Id = 9701, BranchId = 1, PlantId = 1, ProductionOrderId = 9301, IssueNo = "MI-9701", IssuedByUserId = 1, StatusId = draftStatus.Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        db.MaterialIssueItem.Add(new MaterialIssueItem { Id = 9702, MaterialIssueId = 9701, LineNo = 1, ItemId = 1, RawMaterialLotId = 9601, WarehouseId = 1, IssuedQuantity = 1000m, IssuedWeightKg = 1000m, UomId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var createHeatingHandler = new CreateBilletHeatingChargeCommandHandler(db);
        var draftFail = await createHeatingHandler.Handle(new CreateBilletHeatingChargeCommand(new CreateBilletHeatingChargeDto
        {
            BranchId = 1, PlantId = 1, ChargeNo = "BHC-FAIL-DRAFT", ProductionOrderId = 9301, MaterialIssueId = 9701,
            FurnaceMachineId = 1, OperatorUserId = 1, ChargeWeight = 600m, ChargeWeightUomId = 1, StatusId = heatStatus.Id,
            Items = new List<BilletHeatingChargeItemCommandDto> { new() { MaterialIssueItemId = 9702, RawMaterialLotId = 9601, AllocatedQuantity = 600m, HeatedQuantity = 600m, AllocatedUomId = 1, HeatedUomId = 1, NoOfBillets = 6 } }
        }), CancellationToken.None);
        Assert.False(draftFail.IsSuccess);

        // Mark Material Issue ISSUED -> JobCard context now detects ISSUED issue + unheated billets; Partial heating 600 / 1000 succeeds
        var mi = await db.MaterialIssue.FindAsync(9701);
        mi!.StatusId = issuedStatus.Id;
        await db.SaveChangesAsync();

        var jcCtxAfterIssue = await new GetJobCardBilletContextQueryHandler(db).Handle(new GetJobCardBilletContextQuery(9401), CancellationToken.None);
        Assert.NotNull(jcCtxAfterIssue);
        Assert.Equal(9701, jcCtxAfterIssue!.IssuedMaterialIssueId);
        Assert.Equal("MI-9701", jcCtxAfterIssue.IssuedMaterialIssueNo);
        Assert.True(jcCtxAfterIssue.HasRemainingUnheatedBillet);

        var partial1 = await createHeatingHandler.Handle(new CreateBilletHeatingChargeCommand(new CreateBilletHeatingChargeDto
        {
            BranchId = 1, PlantId = 1, ChargeNo = "BHC-PART-1", ProductionOrderId = 9301, MaterialIssueId = 9701,
            FurnaceMachineId = 1, OperatorUserId = 1, ChargeWeight = 600m, ChargeWeightUomId = 1, StatusId = heatStatus.Id,
            Items = new List<BilletHeatingChargeItemCommandDto> { new() { MaterialIssueItemId = 9702, RawMaterialLotId = 9601, AllocatedQuantity = 600m, HeatedQuantity = 600m, AllocatedUomId = 1, HeatedUomId = 1, NoOfBillets = 6 } }
        }), CancellationToken.None);
        Assert.True(partial1.IsSuccess);

        // Heating context now shows 400 remaining out of 1000
        var heatCtx = await new GetHeatingContextQueryHandler(db).Handle(new GetHeatingContextQuery(9701), CancellationToken.None);
        Assert.NotNull(heatCtx);
        Assert.Single(heatCtx!.Items);
        Assert.Equal(400m, heatCtx.Items[0].RemainingQuantity);

        // Over-consumption (401 > 400) fails
        var overConsume = await createHeatingHandler.Handle(new CreateBilletHeatingChargeCommand(new CreateBilletHeatingChargeDto
        {
            BranchId = 1, PlantId = 1, ChargeNo = "BHC-OVER", ProductionOrderId = 9301, MaterialIssueId = 9701,
            FurnaceMachineId = 1, OperatorUserId = 1, ChargeWeight = 401m, ChargeWeightUomId = 1, StatusId = heatStatus.Id,
            Items = new List<BilletHeatingChargeItemCommandDto> { new() { MaterialIssueItemId = 9702, RawMaterialLotId = 9601, AllocatedQuantity = 401m, HeatedQuantity = 401m, AllocatedUomId = 1, HeatedUomId = 1, NoOfBillets = 4 } }
        }), CancellationToken.None);
        Assert.False(overConsume.IsSuccess);

        // Extrusion context auto-populates Machine, Die, Profile, Alloy, and 600 remaining heated qty
        var extCtx = await new GetExtrusionContextQueryHandler(db).Handle(new GetExtrusionContextQuery(9501), CancellationToken.None);
        Assert.NotNull(extCtx);
        Assert.Equal("JC-9401", extCtx!.JobCardNo);
        Assert.Equal("Window Frame", extCtx.ProfileName);
        Assert.Equal("6063", extCtx.AlloyCode);
        Assert.Single(extCtx.HeatingItems);
        Assert.Equal(600m, extCtx.HeatingItems[0].RemainingQuantity);

        // Extrusion -> Cooling -> Stretching -> Cutting -> Output/Rejection context chain
        db.ExtrusionRun.Add(new ExtrusionRun { Id = 9801, BranchId = 1, PlantId = 1, RunNo = "ER-9801", PressMachineId = 1, DieId = 1, ProductionOperationId = 9501, PressExitTemperature = 515m, StatusId = 1, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        db.ExtrusionRunItem.Add(new ExtrusionRunItem { Id = 9802, ExtrusionRunId = 9801, BilletHeatingChargeItemId = extCtx.HeatingItems[0].BilletHeatingChargeItemId, SequenceNo = 1, InputWeight = 600m, OutputWeight = 550m, StatusId = 1, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var coolCtx = await new GetCoolingContextQueryHandler(db).Handle(new GetCoolingContextQuery(9801), CancellationToken.None);
        Assert.NotNull(coolCtx);
        Assert.Equal(515m, coolCtx!.PressExitTemperature);
        Assert.Equal(550m, coolCtx.RemainingWeight);

        db.CoolingLog.Add(new CoolingLog { Id = 9851, BranchId = 1, PlantId = 1, ProductionOperationId = 9501, ExtrusionRunId = 9801, OperatorUserId = 1, CooledWeight = 300m, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var stretchCtx = await new GetStretchingContextQueryHandler(db).Handle(new GetStretchingContextQuery(9801), CancellationToken.None);
        Assert.NotNull(stretchCtx);
        Assert.Equal(300m, stretchCtx!.RemainingWeight);

        db.ProductionBatch.Add(new ProductionBatch { Id = 9901, BranchId = 1, PlantId = 1, BatchNo = "B-9901", ProductionOrderItemId = 9302, ItemId = 1, Quantity = 50m, Weight = 300m, UomId = 1, StatusId = 1, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var cutCtx = await new GetCuttingContextQueryHandler(db).Handle(new GetCuttingContextQuery(9501), CancellationToken.None);
        Assert.NotNull(cutCtx);
        Assert.Single(cutCtx!.Batches);
        Assert.Equal(300m, cutCtx.Batches[0].RemainingWeight);

        db.CuttingLog.Add(new CuttingLog { Id = 9951, BranchId = 1, PlantId = 1, ProductionOperationId = 9501, MachineId = 1, OperatorUserId = 1, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        db.CuttingLogItem.Add(new CuttingLogItem { Id = 9952, BranchId = 1, PlantId = 1, CuttingLogId = 9951, ProductionBatchId = 9901, InputWeight = 300m, OutputWeight = 280m, NoOfPieces = 20, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var outCtx = await new GetOutputRejectionContextQueryHandler(db).Handle(new GetOutputRejectionContextQuery(9501, 9901), CancellationToken.None);
        Assert.NotNull(outCtx);
        Assert.Equal(20m, outCtx!.RemainingPieces);
        Assert.Equal(280m, outCtx.RemainingWeight);

        // Branch / Plant / User scope isolation on workflow context queries
        Assert.Null(await new GetOutputRejectionContextQueryHandler(db).Handle(new GetOutputRejectionContextQuery(9501, 9901, ScopeBranchId: 2), CancellationToken.None));
        Assert.Null(await new GetOutputRejectionContextQueryHandler(db).Handle(new GetOutputRejectionContextQuery(9501, 9901, AllowedPlantIds: new List<int> { 2 }), CancellationToken.None));
        Assert.Null(await new GetOutputRejectionContextQueryHandler(db).Handle(new GetOutputRejectionContextQuery(9501, 9901, FilterByUserId: 999), CancellationToken.None));
        Assert.NotNull(await new GetOutputRejectionContextQueryHandler(db).Handle(new GetOutputRejectionContextQuery(9501, 9901, ScopeBranchId: 1, AllowedPlantIds: new List<int> { 1 }, FilterByUserId: 1), CancellationToken.None));
    }

    private static async Task<int> EnsureStatusAsync(Infrastructure.DB_Connection.ApplicationDbContext db, string group, string code, string name)
    {
        var existing = db.StatusMaster.FirstOrDefault(s => s.StatusGroup == group && s.StatusCode == code);
        if (existing != null) return existing.Id;
        var nextId = (db.StatusMaster.Any() ? db.StatusMaster.Max(s => s.Id) : 9000) + 1;
        db.StatusMaster.Add(new Domain.Entities.Core.StatusMaster
        {
            Id = nextId, BranchId = 1, StatusGroup = group, StatusCode = code, StatusName = name,
            IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        return nextId;
    }

    [Fact]
    public async Task AutoGeneration_SixMachineWorkerIsolation_And_PartialBatchChain_WorkEndToEnd()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var now = DateTime.UtcNow;

        int miIssuedId = await EnsureStatusAsync(db, "MATERIAL_ISSUE", "ISSUED", "Issued");
        int bhDraftId = await EnsureStatusAsync(db, "BILLET_HEATING", "DRAFT", "Draft");
        int bhCompletedId = await EnsureStatusAsync(db, "BILLET_HEATING", "COMPLETED", "Completed");
        await EnsureStatusAsync(db, "EXTRUSION_RUN", "DRAFT", "Draft");
        await EnsureStatusAsync(db, "EXTRUSION_RUN", "COMPLETED", "Completed");
        int jcAssignedId = await EnsureStatusAsync(db, "JOB_CARD", "ASSIGNED", "Assigned");
        int opNotStartedId = await EnsureStatusAsync(db, "PRODUCTION_OPERATION", "NOT_STARTED", "Not Started");
        await EnsureStatusAsync(db, "PRODUCTION_OPERATION", "IN_PROGRESS", "In Progress");

        db.ProcessMaster.AddRange(
            new Domain.Entities.Core.ProcessMaster { Id = 95001, BranchId = 1, ProcessCode = "HEAT", ProcessName = "Billet Heating", IsActive = true, CreatedBy = 1, CreatedOn = now },
            new Domain.Entities.Core.ProcessMaster { Id = 95002, BranchId = 1, ProcessCode = "EXTRU", ProcessName = "Extrusion", IsActive = true, CreatedBy = 1, CreatedOn = now }
        );
        db.ProductionOrder.Add(new ProductionOrder { Id = 95100, BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-AUTO-1", StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOrderItem.Add(new ProductionOrderItem { Id = 95101, ProductionOrderId = 95100, LineNo = 1, ItemId = 1, ProfileId = 1, AlloyId = 1, PlannedQuantity = 1000m, UomId = 1, ProcessRouteId = 1, DieId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOperation.AddRange(
            new ProductionOperation { Id = 95201, BranchId = 1, PlantId = 1, ProductionOrderItemId = 95101, SequenceNo = 10, ProcessId = 95001, MachineId = 1, StatusId = opNotStartedId, IsActive = true, CreatedBy = 1, CreatedOn = now },
            new ProductionOperation { Id = 95202, BranchId = 1, PlantId = 1, ProductionOrderItemId = 95101, SequenceNo = 20, ProcessId = 95002, MachineId = 2, StatusId = opNotStartedId, IsActive = true, CreatedBy = 1, CreatedOn = now }
        );
        db.JobCard.Add(new JobCard { Id = 95301, BranchId = 1, PlantId = 1, ProductionOrderId = 95100, JobCardNo = "JC-AUTO-1", AssignedUserId = 11, StatusId = jcAssignedId, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.JobCardOperation.AddRange(
            new JobCardOperation { Id = 95302, JobCardId = 95301, ProductionOperationId = 95201, StatusId = opNotStartedId, IsActive = true, CreatedBy = 1, CreatedOn = now },
            new JobCardOperation { Id = 95303, JobCardId = 95301, ProductionOperationId = 95202, StatusId = opNotStartedId, IsActive = true, CreatedBy = 1, CreatedOn = now }
        );
        db.JobCardWorker.AddRange(
            new JobCardWorker { Id = 95401, JobCardId = 95301, ProductionOperationId = 95201, UserId = 11, RoleType = "BILLET_HEATING", AssignedByUserId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now },
            new JobCardWorker { Id = 95402, JobCardId = 95301, ProductionOperationId = 95202, UserId = 12, RoleType = "EXTRUSION", AssignedByUserId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now }
        );
        db.RawMaterialLot.Add(new RawMaterialLot { Id = 95501, BranchId = 1, PlantId = 1, LotNumber = "LOT-501", ItemId = 1, AlloyId = 1, HeatNumber = "H1", SourceType = "PURCHASED", ReceivedPieces = 100, CurrentPieces = 100, ReceivedWeightKg = 1000m, CurrentWeightKg = 1000m, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.MaterialIssue.Add(new MaterialIssue { Id = 95601, BranchId = 1, PlantId = 1, ProductionOrderId = 95100, IssueNo = "MI-601", IssuedByUserId = 1, StatusId = miIssuedId, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.MaterialIssueItem.Add(new MaterialIssueItem { Id = 95602, MaterialIssueId = 95601, LineNo = 1, ItemId = 1, RawMaterialLotId = 95501, WarehouseId = 1, IssuedQuantity = 1000m, IssuedWeightKg = 1000m, UomId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        await db.SaveChangesAsync();

        // 1. Auto-generate pending heating charge for User 11
        var res = await StageAutoGenerationHelper.TryGeneratePendingHeatingChargeAsync(db, 95100, 1, CancellationToken.None);
        Assert.True(res.Created);
        var charges = db.BilletHeatingCharge.Where(c => !c.IsDelete).ToList();
        Assert.Single(charges);
        Assert.Equal(11, charges[0].OperatorUserId);
        Assert.Equal(1000m, charges[0].ChargeWeight);

        // 2. 6-machine worker visibility isolation: User 11 sees it, User 21 (different machine) does NOT
        var u11Visible = await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, FilterByUserId: 11), CancellationToken.None);
        var u21Visible = await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, FilterByUserId: 21), CancellationToken.None);
        Assert.Single(u11Visible);
        Assert.Empty(u21Visible);

        // 3. Complete 60% (600kg) in heating -> auto-generates ExtrusionRun (User 12) + remaining 40% HeatingCharge (User 11)
        var chargeItem = db.BilletHeatingChargeItem.First(ci => ci.BilletHeatingChargeId == charges[0].Id);
        var updRes = await new UpdateBilletHeatingChargeCommandHandler(db).Handle(new UpdateBilletHeatingChargeCommand(new UpdateBilletHeatingChargeDto
        {
            Id = charges[0].Id, BranchId = 1, PlantId = 1, ChargeNo = charges[0].ChargeNo, ProductionOrderId = 95100,
            MaterialIssueId = 95601, FurnaceMachineId = 1, OperatorUserId = 11, TargetTemperature = 480m, ActualTemperature = 480m,
            ChargeWeight = 600m, ChargeWeightUomId = 1, StatusId = bhCompletedId, IsActive = true, UpdatedBy = 11,
            Items = new List<BilletHeatingChargeItemCommandDto>
            {
                new() { Id = chargeItem.Id, MaterialIssueItemId = 95602, RawMaterialLotId = 95501, AllocatedQuantity = 600m, HeatedQuantity = 600m, AllocatedUomId = 1, HeatedUomId = 1, NoOfBillets = 6 }
            }
        }), CancellationToken.None);
        Assert.True(updRes.IsSuccess);

        var allCharges = db.BilletHeatingCharge.Where(c => !c.IsDelete).OrderBy(c => c.Id).ToList();
        Assert.Equal(2, allCharges.Count);
        Assert.Equal(400m, allCharges[1].ChargeWeight);
        Assert.Equal(bhDraftId, allCharges[1].StatusId); // Remaining 40% DRAFT

        var extRuns = db.ExtrusionRun.Where(r => !r.IsDelete).ToList();
        Assert.Single(extRuns);
        Assert.Equal(12, extRuns[0].OperatorUserId);

        var u12Runs = await new GetAllExtrusionRunsQueryHandler(db).Handle(new GetAllExtrusionRunsQuery(1, FilterByUserId: 12), CancellationToken.None);
        var u21Runs = await new GetAllExtrusionRunsQueryHandler(db).Handle(new GetAllExtrusionRunsQuery(1, FilterByUserId: 21), CancellationToken.None);
        Assert.Single(u12Runs);
        Assert.Empty(u21Runs);
    }

    [Fact]
    public async Task AutoGeneration_ZeroRemainingAfterRejection_DoesNotCreateDeadRow()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var now = DateTime.UtcNow;

        db.StatusMaster.Add(new Domain.Entities.Core.StatusMaster { Id = 1, BranchId = 1, StatusGroup = "EXTRUSION_RUN", StatusCode = "COMPLETED", StatusName = "Completed", IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOrder.Add(new ProductionOrder { Id = 10, BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-ZERO", StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOrderItem.Add(new ProductionOrderItem { Id = 11, ProductionOrderId = 10, LineNo = 1, ItemId = 1, ProfileId = 1, AlloyId = 1, PlannedQuantity = 100m, UomId = 1, ProcessRouteId = 1, DieId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOperation.Add(new ProductionOperation { Id = 12, BranchId = 1, PlantId = 1, ProductionOrderItemId = 11, SequenceNo = 10, ProcessId = 1, MachineId = 1, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ExtrusionRun.Add(new ExtrusionRun { Id = 13, BranchId = 1, PlantId = 1, RunNo = "ER-ZERO", PressMachineId = 1, DieId = 1, ProductionOperationId = 12, StatusId = 1, CreatedBy = 1, CreatedOn = now });
        db.ExtrusionRunItem.Add(new ExtrusionRunItem { Id = 14, ExtrusionRunId = 13, BilletHeatingChargeItemId = 1, SequenceNo = 1, InputWeight = 100m, OutputWeight = 0m, StatusId = 1, CreatedBy = 1, CreatedOn = now });
        db.CoolingLog.Add(new CoolingLog { Id = 15, BranchId = 1, PlantId = 1, ProductionOperationId = 12, ExtrusionRunId = 13, CooledWeight = 0m, EndTime = now, CreatedBy = 1, CreatedOn = now });
        await db.SaveChangesAsync();

        await StageAutoGenerationHelper.TryGeneratePendingCoolingLogAsync(db, 13, 1, CancellationToken.None);
        Assert.Single(db.CoolingLog.Where(c => !c.IsDelete)); // No new dead CoolingLog

        await StageAutoGenerationHelper.TryGeneratePendingStretchingLogAsync(db, 13, 1, CancellationToken.None);
        Assert.Empty(db.StretchingLog.Where(s => !s.IsDelete)); // No dead StretchingLog
    }

    [Fact]
    public async Task EditAndDeleteLocks_BlockCompletedStages_And_StartedJobCard()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var now = DateTime.UtcNow;

        db.StatusMaster.AddRange(
            new Domain.Entities.Core.StatusMaster { Id = 1, BranchId = 1, StatusGroup = "JOB_CARD", StatusCode = "DRAFT", StatusName = "Draft", IsActive = true, CreatedBy = 1, CreatedOn = now },
            new Domain.Entities.Core.StatusMaster { Id = 2, BranchId = 1, StatusGroup = "PRODUCTION_OPERATION", StatusCode = "IN_PROGRESS", StatusName = "In Progress", IsActive = true, CreatedBy = 1, CreatedOn = now }
        );
        db.ProductionOrder.Add(new ProductionOrder { Id = 50, BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-LOCK", StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOrderItem.Add(new ProductionOrderItem { Id = 51, ProductionOrderId = 50, LineNo = 1, ItemId = 1, ProfileId = 1, AlloyId = 1, PlannedQuantity = 100m, UomId = 1, ProcessRouteId = 1, DieId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOperation.Add(new ProductionOperation { Id = 52, BranchId = 1, PlantId = 1, ProductionOrderItemId = 51, SequenceNo = 10, ProcessId = 1, MachineId = 1, StatusId = 2, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.JobCard.Add(new JobCard { Id = 53, BranchId = 1, PlantId = 1, ProductionOrderId = 50, JobCardNo = "JC-LOCK", StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.JobCardOperation.Add(new JobCardOperation { Id = 54, JobCardId = 53, ProductionOperationId = 52, StatusId = 2, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.BilletHeatingCharge.Add(new BilletHeatingCharge { Id = 55, BranchId = 1, PlantId = 1, ChargeNo = "BHC-LOCK", ProductionOrderId = 50, ProductionOperationId = 52, MaterialIssueId = 1, FurnaceMachineId = 1, ChargeWeight = 100m, ChargeWeightUomId = 1, StatusId = 1, CreatedBy = 1, CreatedOn = now });
        db.CoolingLog.Add(new CoolingLog { Id = 56, BranchId = 1, PlantId = 1, ProductionOperationId = 52, ExtrusionRunId = 1, EndTime = now, CreatedBy = 1, CreatedOn = now });
        db.CuttingLog.Add(new CuttingLog { Id = 57, BranchId = 1, PlantId = 1, ProductionOperationId = 52, MachineId = 1, EndTime = now, IsFinalConfirmation = true, CreatedBy = 1, CreatedOn = now });
        await db.SaveChangesAsync();

        var jcEdit = await new UpdateJobCardCommandHandler(db).Handle(new UpdateJobCardCommand(new UpdateJobCardDto { Id = 53, BranchId = 1, PlantId = 1, ProductionOrderId = 50, JobCardNo = "JC-LOCK", StatusId = 1 }), CancellationToken.None);
        var jcDel = await new DeleteJobCardCommandHandler(db).Handle(new DeleteJobCardCommand(53), CancellationToken.None);
        Assert.False(jcEdit.IsSuccess);
        Assert.False(jcDel.IsSuccess);

        var coolEdit = await new UpdateCoolingLogCommandHandler(db).Handle(new UpdateCoolingLogCommand(new UpdateCoolingLogDto { Id = 56, BranchId = 1, PlantId = 1, ProductionOperationId = 52, ExtrusionRunId = 1 }), CancellationToken.None);
        var coolDel = await new DeleteCoolingLogCommandHandler(db).Handle(new DeleteCoolingLogCommand(56), CancellationToken.None);
        Assert.False(coolEdit.IsSuccess);
        Assert.False(coolDel.IsSuccess);

        var cutEdit = await new UpdateCuttingLogCommandHandler(db).Handle(new UpdateCuttingLogCommand(new UpdateCuttingLogDto { Id = 57, BranchId = 1, PlantId = 1, ProductionOperationId = 52, MachineId = 1 }), CancellationToken.None);
        var cutDel = await new DeleteCuttingLogCommandHandler(db).Handle(new DeleteCuttingLogCommand(57), CancellationToken.None);
        Assert.False(cutEdit.IsSuccess);
        Assert.False(cutDel.IsSuccess);
    }

    [Fact]
    public async Task JobCard_ReassignWorker_InactivateReactivate_AndDelete_WhenHeatingNotStarted()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var now = DateTime.UtcNow;

        int miIssuedId = await EnsureStatusAsync(db, "MATERIAL_ISSUE", "ISSUED", "Issued");
        int bhDraftId = await EnsureStatusAsync(db, "BILLET_HEATING", "DRAFT", "Draft");
        int jcAssignedId = await EnsureStatusAsync(db, "JOB_CARD", "ASSIGNED", "Assigned");
        int opNotStartedId = await EnsureStatusAsync(db, "PRODUCTION_OPERATION", "NOT_STARTED", "Not Started");

        db.ProcessMaster.Add(new Domain.Entities.Core.ProcessMaster { Id = 96001, BranchId = 1, ProcessCode = "HEAT", ProcessName = "Billet Heating", IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOrder.Add(new ProductionOrder { Id = 96100, BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-REASSIGN", StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOrderItem.Add(new ProductionOrderItem { Id = 96101, ProductionOrderId = 96100, LineNo = 1, ItemId = 1, ProfileId = 1, AlloyId = 1, PlannedQuantity = 500m, UomId = 1, ProcessRouteId = 1, DieId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOperation.Add(new ProductionOperation { Id = 96201, BranchId = 1, PlantId = 1, ProductionOrderItemId = 96101, SequenceNo = 10, ProcessId = 96001, MachineId = 1, StatusId = opNotStartedId, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.JobCard.Add(new JobCard { Id = 96301, BranchId = 1, PlantId = 1, ProductionOrderId = 96100, JobCardNo = "JC-REASSIGN", AssignedUserId = 11, StatusId = jcAssignedId, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.JobCardOperation.Add(new JobCardOperation { Id = 96302, JobCardId = 96301, ProductionOperationId = 96201, StatusId = opNotStartedId, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.JobCardWorker.Add(new JobCardWorker { Id = 96401, JobCardId = 96301, ProductionOperationId = 96201, UserId = 11, RoleType = "BILLET_HEATING", AssignedByUserId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.RawMaterialLot.Add(new RawMaterialLot { Id = 96501, BranchId = 1, PlantId = 1, LotNumber = "LOT-96501", ItemId = 1, AlloyId = 1, HeatNumber = "H1", SourceType = "PURCHASED", ReceivedPieces = 50, CurrentPieces = 50, ReceivedWeightKg = 500m, CurrentWeightKg = 500m, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.MaterialRequest.Add(new MaterialRequest { Id = 96600, BranchId = 1, PlantId = 1, ProductionOrderId = 96100, RequestNo = "MR-96600", RequestedByUserId = 1, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.MaterialIssue.Add(new MaterialIssue { Id = 96601, BranchId = 1, PlantId = 1, ProductionOrderId = 96100, MaterialRequestId = 96600, IssueNo = "MI-96601", IssuedByUserId = 1, StatusId = miIssuedId, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.MaterialIssueItem.Add(new MaterialIssueItem { Id = 96602, MaterialIssueId = 96601, LineNo = 1, ItemId = 1, RawMaterialLotId = 96501, WarehouseId = 1, IssuedQuantity = 500m, IssuedWeightKg = 500m, UomId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        await db.SaveChangesAsync();

        var gen = await StageAutoGenerationHelper.TryGeneratePendingHeatingChargeAsync(db, 96100, 1, CancellationToken.None);
        Assert.True(gen.Created);
        Assert.Single(await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, FilterByUserId: 11), CancellationToken.None));

        // 1. Reassign User 11 -> User 12 while heating is still DRAFT
        var jcHandler = new UpdateJobCardCommandHandler(db);
        var reassign = await jcHandler.Handle(new UpdateJobCardCommand(new UpdateJobCardDto
        {
            Id = 96301, BranchId = 1, PlantId = 1, ProductionOrderId = 96100, JobCardNo = "JC-REASSIGN",
            AssignedUserId = 12, StatusId = jcAssignedId, IsActive = true, UpdatedBy = 1,
            Operations = new List<JobCardOperationItemDto> { new() { ProductionOperationId = 96201, StatusId = opNotStartedId, IsActive = true } },
            Workers = new List<JobCardWorkerItemDto> { new() { ProductionOperationId = 96201, UserId = 12, RoleType = "BILLET_HEATING", IsActive = true } }
        }), CancellationToken.None);
        Assert.True(reassign.IsSuccess);
        Assert.Single(db.BilletHeatingCharge.Where(b => b.ProductionOrderId == 96100 && !b.IsDelete));
        Assert.Empty(await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, FilterByUserId: 11), CancellationToken.None));
        Assert.Single(await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, FilterByUserId: 12), CancellationToken.None));

        // 2. Set JobCard Inactive -> pending heating charge disappears for workers, and no duplicate is generated
        var inact = await jcHandler.Handle(new UpdateJobCardCommand(new UpdateJobCardDto
        {
            Id = 96301, BranchId = 1, PlantId = 1, ProductionOrderId = 96100, JobCardNo = "JC-REASSIGN",
            AssignedUserId = 12, StatusId = jcAssignedId, IsActive = false, UpdatedBy = 1,
            Operations = new List<JobCardOperationItemDto> { new() { ProductionOperationId = 96201, StatusId = opNotStartedId, IsActive = true } },
            Workers = new List<JobCardWorkerItemDto> { new() { ProductionOperationId = 96201, UserId = 12, RoleType = "BILLET_HEATING", IsActive = true } }
        }), CancellationToken.None);
        Assert.True(inact.IsSuccess);
        Assert.Empty(await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, FilterByUserId: 12), CancellationToken.None));
        var dupCheck = await StageAutoGenerationHelper.TryGeneratePendingHeatingChargeAsync(db, 96100, 1, CancellationToken.None);
        Assert.False(dupCheck.Created);

        // 3. Reactivate JobCard with updated worker User 13 -> heating reappears with OperatorUserId = 13
        var react = await jcHandler.Handle(new UpdateJobCardCommand(new UpdateJobCardDto
        {
            Id = 96301, BranchId = 1, PlantId = 1, ProductionOrderId = 96100, JobCardNo = "JC-REASSIGN",
            AssignedUserId = 13, StatusId = jcAssignedId, IsActive = true, UpdatedBy = 1,
            Operations = new List<JobCardOperationItemDto> { new() { ProductionOperationId = 96201, StatusId = opNotStartedId, IsActive = true } },
            Workers = new List<JobCardWorkerItemDto> { new() { ProductionOperationId = 96201, UserId = 13, RoleType = "BILLET_HEATING", IsActive = true } }
        }), CancellationToken.None);
        Assert.True(react.IsSuccess);
        Assert.Single(db.BilletHeatingCharge.Where(b => b.ProductionOrderId == 96100 && !b.IsDelete));
        Assert.Single(await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, FilterByUserId: 13), CancellationToken.None));

        // 4. Delete JobCard while heating is DRAFT -> cascades soft-delete to DRAFT heating charge
        var delJc = await new DeleteJobCardCommandHandler(db).Handle(new DeleteJobCardCommand(96301, 1), CancellationToken.None);
        Assert.True(delJc.IsSuccess);
        Assert.Empty(db.BilletHeatingCharge.Where(b => b.ProductionOrderId == 96100 && !b.IsDelete));
    }

    [Fact]
    public async Task ProductionOperation_InactivateReactivate_AndDelete_CascadesToJobCardAndDraftHeating()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var now = DateTime.UtcNow;

        int bhDraftId = await EnsureStatusAsync(db, "BILLET_HEATING", "DRAFT", "Draft");
        int jcAssignedId = await EnsureStatusAsync(db, "JOB_CARD", "ASSIGNED", "Assigned");
        int opNotStartedId = await EnsureStatusAsync(db, "PRODUCTION_OPERATION", "NOT_STARTED", "Not Started");

        db.ProductionOrder.Add(new ProductionOrder { Id = 97100, BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-OPCASCADE", StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOrderItem.Add(new ProductionOrderItem { Id = 97101, ProductionOrderId = 97100, LineNo = 1, ItemId = 1, ProfileId = 1, AlloyId = 1, PlannedQuantity = 400m, UomId = 1, ProcessRouteId = 1, DieId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.ProductionOperation.Add(new ProductionOperation { Id = 97201, BranchId = 1, PlantId = 1, ProductionOrderItemId = 97101, SequenceNo = 10, ProcessId = 1, MachineId = 1, StatusId = opNotStartedId, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.JobCard.Add(new JobCard { Id = 97301, BranchId = 1, PlantId = 1, ProductionOrderId = 97100, JobCardNo = "JC-OPCASCADE", AssignedUserId = 11, StatusId = jcAssignedId, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.JobCardOperation.Add(new JobCardOperation { Id = 97302, JobCardId = 97301, ProductionOperationId = 97201, StatusId = opNotStartedId, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.JobCardWorker.Add(new JobCardWorker { Id = 97401, JobCardId = 97301, ProductionOperationId = 97201, UserId = 11, RoleType = "BILLET_HEATING", AssignedByUserId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now });
        db.BilletHeatingCharge.Add(new BilletHeatingCharge { Id = 97501, BranchId = 1, PlantId = 1, ChargeNo = "BHC-OPC", ProductionOrderId = 97100, ProductionOperationId = 97201, MaterialIssueId = 1, FurnaceMachineId = 1, OperatorUserId = 11, ChargeWeight = 400m, ChargeWeightUomId = 1, StatusId = bhDraftId, IsActive = true, CreatedBy = 1, CreatedOn = now });
        await db.SaveChangesAsync();

        var opHandler = new UpdateProductionOperationCommandHandler(db);
        // 1. Inactivate ProductionOperation -> JobCard & DRAFT BilletHeatingCharge become inactive and hidden from worker
        var inact = await opHandler.Handle(new UpdateProductionOperationCommand(new UpdateProductionOperationDto
        {
            Id = 97201, BranchId = 1, PlantId = 1, ProductionOrderItemId = 97101, ProcessRouteStepId = 1,
            SequenceNo = 10, ProcessId = 1, MachineId = 1, StatusId = opNotStartedId, IsActive = false, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(inact.IsSuccess);
        Assert.Empty(await new GetAllJobCardsQueryHandler(db).Handle(new GetAllJobCardsQuery(1, FilterByUserId: 11), CancellationToken.None));
        Assert.Empty(await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, FilterByUserId: 11), CancellationToken.None));

        // 2. Reactivate ProductionOperation with new MachineId = 2 -> JobCard & Heating reappear with FurnaceMachineId = 2
        var react = await opHandler.Handle(new UpdateProductionOperationCommand(new UpdateProductionOperationDto
        {
            Id = 97201, BranchId = 1, PlantId = 1, ProductionOrderItemId = 97101, ProcessRouteStepId = 1,
            SequenceNo = 10, ProcessId = 1, MachineId = 2, StatusId = opNotStartedId, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(react.IsSuccess);
        Assert.Single(await new GetAllJobCardsQueryHandler(db).Handle(new GetAllJobCardsQuery(1, FilterByUserId: 11), CancellationToken.None));
        var heating = db.BilletHeatingCharge.First(b => b.Id == 97501);
        Assert.True(heating.IsActive);
        Assert.Equal(2, heating.FurnaceMachineId);

        // 3. Delete ProductionOperation -> cascades soft-delete to JobCardOperation, JobCard, and DRAFT BilletHeatingCharge
        var del = await new DeleteProductionOperationCommandHandler(db).Handle(new DeleteProductionOperationCommand(97201, 1), CancellationToken.None);
        Assert.True(del.IsSuccess);
        Assert.True(db.JobCard.First(j => j.Id == 97301).IsDelete);
        Assert.True(db.BilletHeatingCharge.First(b => b.Id == 97501).IsDelete);
    }
}
