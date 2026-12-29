using Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Commands;
using Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Queries;
using Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.CuttingLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ExtrusionRun.Commands;
using Arna.Aluminium.Extrusion.Application.Core.JobCard.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOutput.Commands;
using Arna.Aluminium.Extrusion.Application.Core.StretchingLog.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class Phase5Flow2AndConcurrencyTests
{
    private static async Task<Dictionary<string, StatusMasterEntity>> SeedFlow2StatusesAsync(ApplicationDbContext db)
    {
        var specs = new (string Group, string Code, string Name)[]
        {
            ("DIE", "ACTIVE", "Active"),
            ("PRODUCTION_ORDER", "DRAFT", "Draft"), ("PRODUCTION_ORDER", "RELEASED", "Released"),
            ("PRODUCTION_ORDER", "IN_PROGRESS", "In Progress"), ("PRODUCTION_ORDER", "COMPLETED", "Completed"),
            ("PRODUCTION_OPERATION", "NOT_STARTED", "Not Started"), ("PRODUCTION_OPERATION", "IN_PROGRESS", "In Progress"),
            ("PRODUCTION_OPERATION", "PARTIALLY_COMPLETED", "Partial"), ("PRODUCTION_OPERATION", "COMPLETED", "Completed"),
            ("JOB_CARD", "DRAFT", "Draft"), ("JOB_CARD", "ASSIGNED", "Assigned"),
            ("JOB_CARD", "IN_PROGRESS", "In Progress"), ("JOB_CARD", "COMPLETED", "Completed"),
            ("MATERIAL_ISSUE", "DRAFT", "Draft"), ("MATERIAL_ISSUE", "ISSUED", "Issued"),
            ("BILLET_HEATING", "DRAFT", "Draft"), ("BILLET_HEATING", "HEATING", "Heating"), ("BILLET_HEATING", "COMPLETED", "Completed"),
            ("EXTRUSION_RUN", "DRAFT", "Draft"), ("EXTRUSION_RUN", "RUNNING", "Running"), ("EXTRUSION_RUN", "COMPLETED", "Completed"),
            ("PRODUCTION_BATCH", "WIP", "WIP"), ("PRODUCTION_BATCH", "COMPLETED", "Completed"),
            ("PRODUCTION_OUTPUT", "PENDING", "Pending"), ("PRODUCTION_OUTPUT", "ACCEPTED", "Accepted"),
            ("WIP_BATCH", "AVAILABLE", "Available")
        };

        var ho = await db.Company.FirstOrDefaultAsync(h => h.Id == 1);
        if (ho == null)
        {
            db.Company.Add(new Domain.Entities.AccessControl.Company { Id = 1, CompanyCode = "HO1", CompanyName = "Test HO", IsActive = true, IsDelete = false });
            await db.SaveChangesAsync();
        }
        var co = await db.Branch.FirstOrDefaultAsync(c => c.Id == 1);
        if (co != null && !co.CompanyId.HasValue)
        {
            co.CompanyId = 1;
            await db.SaveChangesAsync();
        }

        var existing = await db.StatusMaster.ToListAsync();
        var map = new Dictionary<string, StatusMasterEntity>(StringComparer.OrdinalIgnoreCase);
        foreach (var ex in existing) map[$"{ex.StatusGroup}:{ex.StatusCode}"] = ex;

        foreach (var (g, c, n) in specs)
        {
            var key = $"{g}:{c}";
            if (map.ContainsKey(key)) continue;
            var st = new StatusMasterEntity
            {
                BranchId = 1, StatusGroup = g, StatusCode = c, StatusName = n,
                IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow
            };
            db.StatusMaster.Add(st);
            map[key] = st;
        }
        await db.SaveChangesAsync();
        return map;
    }

    private static async Task<(ProductionOrder Po, ProductionOperation HeatOp, ProductionOperation ExtrudeOp, ProductionOperation CutOp, JobCard Jc)> SeedOrderWithOpsAndJobCardAsync(
        ApplicationDbContext db,
        Dictionary<string, StatusMasterEntity> s)
    {
        var now = DateTime.UtcNow;
        db.Uom.Add(new Domain.Entities.Core.Uom { Id = 201, BranchId = 1, UomCode = "KG", UomName = "Kg", IsActive = true });
        db.Alloy.Add(new Domain.Entities.Core.Alloy { Id = 201, BranchId = 1, AlloyCode = "6063", AlloyName = "6063", IsActive = true });
        db.ProfileMaster.Add(new Domain.Entities.Core.ProfileMaster { Id = 201, BranchId = 1, ItemId = 201, ProfileCode = "P-201", ProfileName = "Bar", AlloyId = 201, StandardLengthMm = 3600m, IsActive = true });
        db.DieMaster.Add(new Domain.Entities.Core.DieMaster { Id = 201, BranchId = 1, PlantId = 1, DieCode = "D-201", DieName = "Die 201", ProfileId = 201, StatusId = s["DIE:ACTIVE"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now });

        db.ProcessMaster.AddRange(
            new Domain.Entities.Core.ProcessMaster { Id = 201, BranchId = 1, ProcessCode = "HEAT", ProcessName = "Billet Heating", IsActive = true },
            new Domain.Entities.Core.ProcessMaster { Id = 202, BranchId = 1, ProcessCode = "EXTRU", ProcessName = "Extrusion", IsActive = true },
            new Domain.Entities.Core.ProcessMaster { Id = 203, BranchId = 1, ProcessCode = "CUT", ProcessName = "Cutting", IsActive = true }
        );
        db.Machine.Add(new Domain.Entities.Core.Machine { Id = 201, BranchId = 1, PlantId = 1, MachineCode = "M-201", MachineName = "Press & Furnace", MachineTypeId = 1, IsActive = true });
        db.ReasonCode.Add(new Domain.Entities.Core.ReasonCode { Id = 201, BranchId = 1, Code = "REJ-LEN", Description = "Short Length", IsActive = true });

        db.Users.AddRange(
            new Users { Id = 301, BranchId = 1, FirstName = "Worker", LastName = "A", EmailId = "wa@test.com", UserName = "workera", Password = "x", ContactNo = "1", UserTypeId = 2, IsActive = true, CreatedBy = 1, CreatedOn = now },
            new Users { Id = 302, BranchId = 1, FirstName = "Worker", LastName = "B", EmailId = "wb@test.com", UserName = "workerb", Password = "x", ContactNo = "2", UserTypeId = 2, IsActive = true, CreatedBy = 1, CreatedOn = now }
        );

        var po = new Domain.Entities.Core.ProductionOrder { Id = 501, BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-F2-100", StatusId = s["PRODUCTION_ORDER:RELEASED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        db.ProductionOrder.Add(po);
        var poi = new ProductionOrderItem { Id = 502, ProductionOrderId = 501, LineNo = 1, ItemId = 201, ProfileId = 201, AlloyId = 201, PlannedQuantity = 100m, UomId = 201, ProcessRouteId = 1, DieId = 201, RequiredLengthMm = 3600m, IsActive = true, CreatedBy = 1, CreatedOn = now };
        db.ProductionOrderItem.Add(poi);

        var heatOp = new Domain.Entities.Core.ProductionOperation { Id = 601, BranchId = 1, PlantId = 1, ProductionOrderItemId = 502, SequenceNo = 10, ProcessId = 201, MachineId = 201, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        var extrudeOp = new Domain.Entities.Core.ProductionOperation { Id = 602, BranchId = 1, PlantId = 1, ProductionOrderItemId = 502, SequenceNo = 20, ProcessId = 202, MachineId = 201, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        var cutOp = new Domain.Entities.Core.ProductionOperation { Id = 603, BranchId = 1, PlantId = 1, ProductionOrderItemId = 502, SequenceNo = 30, ProcessId = 203, MachineId = 201, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        db.ProductionOperation.AddRange(heatOp, extrudeOp, cutOp);

        var jc = new Domain.Entities.Core.JobCard { Id = 701, BranchId = 1, PlantId = 1, ProductionOrderId = 501, JobCardNo = "JC-F2-100", StatusId = s["JOB_CARD:DRAFT"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        db.JobCard.Add(jc);
        db.JobCardOperation.AddRange(
            new JobCardOperation { JobCardId = 701, ProductionOperationId = 601, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now },
            new JobCardOperation { JobCardId = 701, ProductionOperationId = 602, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now },
            new JobCardOperation { JobCardId = 701, ProductionOperationId = 603, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now }
        );

        await db.SaveChangesAsync();
        return (po, heatOp, extrudeOp, cutOp, jc);
    }

    [Fact]
    public async Task Flow2_MaterialIssueGate_ExtrusionAutoChain_CuttingToOutputAndRejectionBalance_Succeeds()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedFlow2StatusesAsync(db);
        var (po, heatOp, extrudeOp, cutOp, jc) = await SeedOrderWithOpsAndJobCardAsync(db, s);
        var t0 = DateTime.UtcNow.AddHours(-5);

        // 1. Strict Material Issue Gate: submitting JobCard before Material Issue returns MATERIAL_NOT_ISSUED and keeps DRAFT
        var blockedSubmit = await new UpdateJobCardCommandHandler(db).Handle(new UpdateJobCardCommand(new UpdateJobCardDto
        {
            Id = jc.Id, BranchId = 1, PlantId = 1, ProductionOrderId = po.Id, JobCardNo = jc.JobCardNo,
            StatusId = s["JOB_CARD:ASSIGNED"].Id, IsActive = true, UpdatedBy = 1,
            Workers = new List<JobCardWorkerItemDto> { new() { UserId = 301, ProductionOperationId = heatOp.Id, RoleType = "OPERATOR", IsActive = true } }
        }), CancellationToken.None);

        Assert.False(blockedSubmit.IsSuccess);
        Assert.Equal("MATERIAL_NOT_ISSUED", blockedSubmit.ErrorCode);
        Assert.Equal(s["JOB_CARD:DRAFT"].Id, (await db.JobCard.AsNoTracking().FirstAsync(x => x.Id == jc.Id)).StatusId);

        // 2. Post Material Issue (100 kg) -> JobCard submits to ASSIGNED & auto-creates DRAFT BilletHeatingCharge
        db.RawMaterialLot.Add(new RawMaterialLot { Id = 801, BranchId = 1, PlantId = 1, LotNumber = "LOT-F2", ItemId = 201, AlloyId = 201, DiameterMm = 178m, CutLengthMm = 650m, ReceivedPieces = 100m, CurrentPieces = 100m, ReceivedWeightKg = 100m, CurrentWeightKg = 100m, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        db.MaterialRequest.Add(new Domain.Entities.Core.MaterialRequest { Id = 802, BranchId = 1, PlantId = 1, RequestNo = "MR-F2", ProductionOrderId = po.Id, RequestedByUserId = 1, RequestDate = t0, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        db.MaterialIssue.Add(new Domain.Entities.Core.MaterialIssue { Id = 803, BranchId = 1, PlantId = 1, IssueNo = "MI-F2", ProductionOrderId = po.Id, MaterialRequestId = 802, IssuedByUserId = 1, IssueDateTime = t0, StatusId = s["MATERIAL_ISSUE:ISSUED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        db.MaterialIssueItem.Add(new MaterialIssueItem { Id = 804, MaterialIssueId = 803, LineNo = 1, ItemId = 201, RawMaterialLotId = 801, WarehouseId = 1, IssuedQuantity = 100m, IssuedWeightKg = 100m, UomId = 201, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        await db.SaveChangesAsync();

        db.MaterialIssueItem.Add(new MaterialIssueItem
        {
            Id = 805, MaterialIssueId = 803, LineNo = 2, ItemId = 201, RawMaterialLotId = 801,
            WarehouseId = 1, IssuedQuantity = 50, UomId = 201, IsActive = false,
            CreatedBy = 1, CreatedOn = t0, UpdatedBy = 1, UpdatedOn = t0
        });
        await db.SaveChangesAsync();
        var beforeAssignment = await StageAutoGenerationHelper.TryGeneratePendingHeatingChargeAsync(db, po.Id, 1, CancellationToken.None);
        Assert.False(beforeAssignment.Created);
        Assert.False(await db.BilletHeatingCharge.AsNoTracking().AnyAsync());

        var allowedSubmit = await new UpdateJobCardCommandHandler(db).Handle(new UpdateJobCardCommand(new UpdateJobCardDto
        {
            Id = jc.Id, BranchId = 1, PlantId = 1, ProductionOrderId = po.Id, JobCardNo = jc.JobCardNo,
            StatusId = s["JOB_CARD:ASSIGNED"].Id, IsActive = true, UpdatedBy = 1,
            Operations = new List<JobCardOperationItemDto>
            {
                new() { ProductionOperationId = heatOp.Id, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true },
                new() { ProductionOperationId = extrudeOp.Id, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true },
                new() { ProductionOperationId = cutOp.Id, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true }
            },
            Workers = new List<JobCardWorkerItemDto>
            {
                new() { UserId = 301, ProductionOperationId = heatOp.Id, RoleType = "OPERATOR", IsActive = true },
                new() { UserId = 301, ProductionOperationId = extrudeOp.Id, RoleType = "OPERATOR", IsActive = true },
                new() { UserId = 301, ProductionOperationId = cutOp.Id, RoleType = "OPERATOR", IsActive = true }
            }
        }), CancellationToken.None);
        Assert.True(allowedSubmit.IsSuccess, allowedSubmit.Message);

        var bh = await db.BilletHeatingCharge.FirstOrDefaultAsync(b => b.ProductionOrderId == po.Id);
        Assert.NotNull(bh);
        var bhItem = await db.BilletHeatingChargeItem.FirstAsync(i => i.BilletHeatingChargeId == bh!.Id);

        Assert.Equal(804, bhItem.MaterialIssueItemId);
        Assert.Equal(100m, bh!.ChargeWeight);
        Assert.Single(await db.BilletHeatingChargeItem.AsNoTracking().Where(i => i.BilletHeatingChargeId == bh.Id).ToListAsync());

        // 3. Complete Billet Heating -> auto-creates ExtrusionRun
        var bhComplete = await new UpdateBilletHeatingChargeCommandHandler(db).Handle(new UpdateBilletHeatingChargeCommand(new UpdateBilletHeatingChargeDto
        {
            Id = bh!.Id, BranchId = 1, PlantId = 1, ChargeNo = bh.ChargeNo, ProductionOrderId = po.Id,
            ProductionOperationId = heatOp.Id, MaterialIssueId = 803, FurnaceMachineId = 201, OperatorUserId = 301,
            ChargeWeight = 100m, ChargeWeightUomId = 201, StartTime = t0.AddMinutes(5), EndTime = t0.AddMinutes(30),
            StatusId = s["BILLET_HEATING:COMPLETED"].Id, IsFinalConfirmation = true, IsActive = true, UpdatedBy = 301,
            Items = new List<BilletHeatingChargeItemCommandDto> { new() { MaterialIssueItemId = 804, RawMaterialLotId = 801, AllocatedQuantity = 100m, HeatedQuantity = 100m, AllocatedUomId = 201, HeatedUomId = 201, NoOfBillets = 1 } }
        }), CancellationToken.None);
        Assert.True(bhComplete.IsSuccess, bhComplete.Message);

        var ext = await db.ExtrusionRun.FirstOrDefaultAsync(r => r.ProductionOperationId == extrudeOp.Id);
        Assert.NotNull(ext);
        var extItemBhId = (await db.ExtrusionRunItem.FirstAsync(i => i.ExtrusionRunId == ext!.Id && !i.IsDelete)).BilletHeatingChargeItemId;

        // 4. Complete ExtrusionRun -> auto-creates CoolingLog
        var extComplete = await new UpdateExtrusionRunCommandHandler(db).Handle(new UpdateExtrusionRunCommand(new UpdateExtrusionRunDto
        {
            Id = ext!.Id, BranchId = 1, PlantId = 1, RunNo = ext.RunNo, PressMachineId = 201, DieId = 201,
            OperatorUserId = 301, ProductionOperationId = extrudeOp.Id, PressExitTemperature = 515m,
            StatusId = s["EXTRUSION_RUN:COMPLETED"].Id, IsFinalConfirmation = true, IsActive = true, UpdatedBy = 301,
            Items = new List<ExtrusionRunItemCommandDto> { new() { BilletHeatingChargeItemId = extItemBhId, SequenceNo = 1, InputWeight = 100m, OutputWeight = 95m, ButtScrapWeight = 5m, StatusId = s["EXTRUSION_RUN:COMPLETED"].Id, StartTime = t0.AddMinutes(35), EndTime = t0.AddMinutes(50), IsActive = true } }
        }), CancellationToken.None);
        Assert.True(extComplete.IsSuccess, extComplete.Message);

        var cool = await db.CoolingLog.FirstOrDefaultAsync(c => c.ExtrusionRunId == ext.Id);
        Assert.NotNull(cool);

        // 5. Complete Cooling -> auto-creates StretchingLog
        var coolComplete = await new UpdateCoolingLogCommandHandler(db).Handle(new UpdateCoolingLogCommand(new UpdateCoolingLogDto
        {
            Id = cool!.Id, BranchId = 1, PlantId = 1, ProductionOperationId = cool.ProductionOperationId, ExtrusionRunId = ext.Id,
            MachineId = 201, OperatorUserId = 301, CooledWeight = 95m, CoolingMethod = "AIR", CoolingMedium = "FAN",
            StartTime = t0.AddMinutes(52), EndTime = t0.AddMinutes(65), IsFinalConfirmation = true, IsActive = true, UpdatedBy = 301
        }), CancellationToken.None);
        Assert.True(coolComplete.IsSuccess, coolComplete.Message);

        var stretch = await db.StretchingLog.FirstOrDefaultAsync(st => st.ExtrusionRunId == ext.Id);
        Assert.NotNull(stretch);

        // 6. Complete Stretching -> creates ProductionBatch WIP & CuttingLog
        var stretchComplete = await new UpdateStretchingLogCommandHandler(db).Handle(new UpdateStretchingLogCommand(new UpdateStretchingLogDto
        {
            Id = stretch!.Id, BranchId = 1, PlantId = 1, ExtrusionRunId = ext.Id, MachineId = 201,
            ProductionOperationId = stretch.ProductionOperationId, OperatorUserId = 301,
            InputLengthMm = 36000m, OutputLengthMm = 36360m, StretchPercent = 1m, InputWeight = 95m, OutputWeight = 92m,
            StartTime = t0.AddMinutes(68), EndTime = t0.AddMinutes(80), IsFinalConfirmation = true, IsActive = true, UpdatedBy = 301
        }), CancellationToken.None);
        Assert.True(stretchComplete.IsSuccess, stretchComplete.Message);

        var batch = await db.ProductionBatch.FirstOrDefaultAsync(b => b.ProductionOrderItemId == 502);
        var cut = await db.CuttingLog.FirstOrDefaultAsync(c => c.ProductionOperationId == cutOp.Id);
        Assert.NotNull(batch);
        Assert.NotNull(cut);

        // 7. Complete Cutting (20 pcs / 92 kg) -> auto-creates Pending ProductionOutput queue entry
        var cutComplete = await new UpdateCuttingLogCommandHandler(db).Handle(new UpdateCuttingLogCommand(new UpdateCuttingLogDto
        {
            Id = cut!.Id, BranchId = 1, PlantId = 1, ProductionOperationId = cutOp.Id, MachineId = 201,
            OperatorUserId = 301, RequiredLengthMm = 3600m,
            StartTime = t0.AddMinutes(82), EndTime = t0.AddMinutes(100), IsFinalConfirmation = true, IsActive = true, UpdatedBy = 301,
            Items = new List<CuttingLogItemCommandDto> { new() { ProductionBatchId = batch!.Id, InputWeight = 92m, OutputLengthMm = 3600m, OutputWeight = 90m, NoOfPieces = 20, IsActive = true } }
        }), CancellationToken.None);
        Assert.True(cutComplete.IsSuccess, cutComplete.Message);

        var pendingOutput = await db.ProductionOutput.FirstOrDefaultAsync(o => o.ProductionBatchId == batch!.Id);
        Assert.NotNull(pendingOutput);
        Assert.Equal(s["PRODUCTION_OUTPUT:PENDING"].Id, pendingOutput!.StatusId);

        // 8. Output balance check: Accepted (18) + Rejected (3) = 21 > Cut (20) MUST fail; Accepted (18) + Rejected (2) = 20 succeeds
        var overBalance = await new UpdateProductionOutputCommandHandler(db).Handle(new UpdateProductionOutputCommand(new UpdateProductionOutputDto
        {
            Id = pendingOutput.Id, BranchId = 1, PlantId = 1, ProductionBatchId = batch.Id, ProductionOperationId = cutOp.Id,
            OperatorUserId = 301, Quantity = 18m, UomId = 201, Weight = 81m, OutputDateTime = t0.AddMinutes(105),
            StatusId = s["PRODUCTION_OUTPUT:ACCEPTED"].Id, RejectedQuantity = 3m, ReasonCodeId = 201, IsFinalConfirmation = true, IsActive = true, UpdatedBy = 301
        }), CancellationToken.None);
        Assert.False(overBalance.IsSuccess);

        var validOutput = await new UpdateProductionOutputCommandHandler(db).Handle(new UpdateProductionOutputCommand(new UpdateProductionOutputDto
        {
            Id = pendingOutput.Id, BranchId = 1, PlantId = 1, ProductionBatchId = batch.Id, ProductionOperationId = cutOp.Id,
            OperatorUserId = 301, Quantity = 18m, UomId = 201, Weight = 81m, OutputDateTime = t0.AddMinutes(105),
            StatusId = s["PRODUCTION_OUTPUT:ACCEPTED"].Id, RejectedQuantity = 2m, RejectedWeight = 9m, ReasonCodeId = 201,
            IsFinalConfirmation = true, AllowShortageClosure = true, ShortageClosureReason = "Batch cut finished", IsActive = true, UpdatedBy = 301
        }), CancellationToken.None);
        Assert.True(validOutput.IsSuccess, validOutput.Message);

        Assert.Equal(1, await db.ProductionRejection.CountAsync(r => r.ProductionOperationId == cutOp.Id && r.RejectedQuantity == 2m));
        Assert.Equal(s["PRODUCTION_ORDER:COMPLETED"].Id, (await db.ProductionOrder.AsNoTracking().FirstAsync(x => x.Id == po.Id)).StatusId);
        Assert.Equal(s["JOB_CARD:COMPLETED"].Id, (await db.JobCard.AsNoTracking().FirstAsync(x => x.Id == jc.Id)).StatusId);
    }

    [Fact]
    public async Task MultiWorkerConcurrency_ModeAClaimReleasePartial_And_ModeBQuotaSplit_BehaveSafely()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedFlow2StatusesAsync(db);
        var (po, heatOp, _, _, jc) = await SeedOrderWithOpsAndJobCardAsync(db, s);
        var t0 = DateTime.UtcNow.AddHours(-2);

        db.RawMaterialLot.Add(new RawMaterialLot { Id = 901, BranchId = 1, PlantId = 1, LotNumber = "LOT-MW", ItemId = 201, AlloyId = 201, DiameterMm = 178m, CutLengthMm = 650m, ReceivedPieces = 100m, CurrentPieces = 100m, ReceivedWeightKg = 100m, CurrentWeightKg = 100m, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        db.MaterialRequest.Add(new Domain.Entities.Core.MaterialRequest { Id = 900, BranchId = 1, PlantId = 1, RequestNo = "MR-MW", ProductionOrderId = po.Id, RequestedByUserId = 1, RequestDate = t0, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        db.MaterialIssue.Add(new Domain.Entities.Core.MaterialIssue { Id = 902, BranchId = 1, PlantId = 1, IssueNo = "MI-MW", ProductionOrderId = po.Id, MaterialRequestId = 900, IssuedByUserId = 1, IssueDateTime = t0, StatusId = s["MATERIAL_ISSUE:ISSUED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        db.MaterialIssueItem.Add(new MaterialIssueItem { Id = 903, MaterialIssueId = 902, LineNo = 1, ItemId = 201, RawMaterialLotId = 901, WarehouseId = 1, IssuedQuantity = 100m, IssuedWeightKg = 100m, UomId = 201, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        await db.SaveChangesAsync();

        // Mode A: Both Worker A (301) and Worker B (302) assigned without AllocatedQuantity
        var jcModeA = await new UpdateJobCardCommandHandler(db).Handle(new UpdateJobCardCommand(new UpdateJobCardDto
        {
            Id = jc.Id, BranchId = 1, PlantId = 1, ProductionOrderId = po.Id, JobCardNo = jc.JobCardNo,
            StatusId = s["JOB_CARD:ASSIGNED"].Id, IsActive = true, UpdatedBy = 1,
            Operations = new List<JobCardOperationItemDto> { new() { ProductionOperationId = heatOp.Id, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true } },
            Workers = new List<JobCardWorkerItemDto>
            {
                new() { UserId = 301, ProductionOperationId = heatOp.Id, RoleType = "OPERATOR", IsActive = true },
                new() { UserId = 302, ProductionOperationId = heatOp.Id, RoleType = "OPERATOR", IsActive = true }
            }
        }), CancellationToken.None);
        Assert.True(jcModeA.IsSuccess, jcModeA.Message);

        var sharedCharge = await db.BilletHeatingCharge.FirstAsync(b => b.ProductionOrderId == po.Id);
        Assert.Null(sharedCharge.ClaimedByUserId);

        // Worker A claims; Worker B claim is rejected; Supervisor releases; Worker B claims; Worker B submits partial 50 of 100 -> new unclaimed 50 generated
        Assert.True((await new ClaimStageTaskCommandHandler(db).Handle(new ClaimStageTaskCommand("BILLET_HEATING", sharedCharge.Id, 301), CancellationToken.None)).IsSuccess);
        var workerBBlocked = await new ClaimStageTaskCommandHandler(db).Handle(new ClaimStageTaskCommand("BILLET_HEATING", sharedCharge.Id, 302), CancellationToken.None);
        Assert.False(workerBBlocked.IsSuccess);
        Assert.Contains("claimed", workerBBlocked.Message, StringComparison.OrdinalIgnoreCase);

        // Supervisor releases claim
        Assert.True((await new ReleaseStageTaskClaimCommandHandler(db).Handle(new ReleaseStageTaskClaimCommand("BILLET_HEATING", sharedCharge.Id, 1, AllowOverrideOtherUsers: true), CancellationToken.None)).IsSuccess);
        Assert.True((await new ClaimStageTaskCommandHandler(db).Handle(new ClaimStageTaskCommand("BILLET_HEATING", sharedCharge.Id, 302), CancellationToken.None)).IsSuccess);

        var partialRes = await new UpdateBilletHeatingChargeCommandHandler(db).Handle(new UpdateBilletHeatingChargeCommand(new UpdateBilletHeatingChargeDto
        {
            Id = sharedCharge.Id, BranchId = 1, PlantId = 1, ChargeNo = sharedCharge.ChargeNo, ProductionOrderId = po.Id,
            ProductionOperationId = heatOp.Id, MaterialIssueId = 902, FurnaceMachineId = 201, OperatorUserId = 302,
            ChargeWeight = 50m, ChargeWeightUomId = 201, StartTime = t0.AddMinutes(5), EndTime = t0.AddMinutes(25),
            StatusId = s["BILLET_HEATING:COMPLETED"].Id, IsFinalConfirmation = false, IsActive = true, UpdatedBy = 302,
            Items = new List<BilletHeatingChargeItemCommandDto> { new() { MaterialIssueItemId = 903, RawMaterialLotId = 901, AllocatedQuantity = 50m, HeatedQuantity = 50m, AllocatedUomId = 201, HeatedUomId = 201, NoOfBillets = 1 } }
        }), CancellationToken.None);
        Assert.True(partialRes.IsSuccess, partialRes.Message);

        var charges = await db.BilletHeatingCharge.AsNoTracking().Where(b => b.ProductionOrderId == po.Id && !b.IsDelete).OrderBy(b => b.Id).ToListAsync();
        Assert.Equal(2, charges.Count);
        Assert.Null(charges[1].ClaimedByUserId);
        Assert.Equal(50m, charges[1].ChargeWeight);

        // Mode B Validation & Explicit Quota Split (Worker A = 60, Worker B = 40) on a fresh PO
        var po2 = new Domain.Entities.Core.ProductionOrder { Id = 1501, BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-MODEB", StatusId = s["PRODUCTION_ORDER:RELEASED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = t0 };
        var poi2 = new ProductionOrderItem { Id = 1502, ProductionOrderId = 1501, LineNo = 1, ItemId = 201, ProfileId = 201, AlloyId = 201, PlannedQuantity = 100m, UomId = 201, ProcessRouteId = 1, DieId = 201, IsActive = true, CreatedBy = 1, CreatedOn = t0 };
        var heatOp2 = new Domain.Entities.Core.ProductionOperation { Id = 1601, BranchId = 1, PlantId = 1, ProductionOrderItemId = 1502, SequenceNo = 10, ProcessId = 201, MachineId = 201, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = t0 };
        db.ProductionOrder.Add(po2);
        db.ProductionOrderItem.Add(poi2);
        db.ProductionOperation.Add(heatOp2);
        db.MaterialRequest.Add(new Domain.Entities.Core.MaterialRequest { Id = 1900, BranchId = 1, PlantId = 1, RequestNo = "MR-MODEB", ProductionOrderId = 1501, RequestedByUserId = 1, RequestDate = t0, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        db.MaterialIssue.Add(new Domain.Entities.Core.MaterialIssue { Id = 1902, BranchId = 1, PlantId = 1, IssueNo = "MI-MODEB", ProductionOrderId = 1501, MaterialRequestId = 1900, IssuedByUserId = 1, IssueDateTime = t0, StatusId = s["MATERIAL_ISSUE:ISSUED"].Id, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        db.MaterialIssueItem.Add(new MaterialIssueItem { Id = 1903, MaterialIssueId = 1902, LineNo = 1, ItemId = 201, RawMaterialLotId = 901, WarehouseId = 1, IssuedQuantity = 100m, IssuedWeightKg = 100m, UomId = 201, IsActive = true, CreatedBy = 1, CreatedOn = t0 });
        await db.SaveChangesAsync();

        // Quota > Planned (70 + 40 = 110 > 100) MUST fail
        var badQuota = await new CreateJobCardCommandHandler(db).Handle(new CreateJobCardCommand(new CreateJobCardDto
        {
            BranchId = 1, PlantId = 1, ProductionOrderId = 1501, JobCardNo = "JC-BADQ", StatusId = s["JOB_CARD:ASSIGNED"].Id, IsActive = true, CreatedBy = 1,
            Workers = new List<JobCardWorkerItemDto>
            {
                new() { UserId = 301, ProductionOperationId = 1601, RoleType = "OPERATOR", AllocatedQuantity = 70m, IsActive = true },
                new() { UserId = 302, ProductionOperationId = 1601, RoleType = "OPERATOR", AllocatedQuantity = 40m, IsActive = true }
            }
        }), CancellationToken.None);
        Assert.False(badQuota.IsSuccess);

        // Valid 60 + 40 spawns 2 isolated pre-claimed tasks
        var okQuota = await new CreateJobCardCommandHandler(db).Handle(new CreateJobCardCommand(new CreateJobCardDto
        {
            BranchId = 1, PlantId = 1, ProductionOrderId = 1501, JobCardNo = "JC-MODEB", StatusId = s["JOB_CARD:ASSIGNED"].Id, IsActive = true, CreatedBy = 1,
            Operations = new List<JobCardOperationItemDto> { new() { ProductionOperationId = 1601, StatusId = s["PRODUCTION_OPERATION:NOT_STARTED"].Id, IsActive = true } },
            Workers = new List<JobCardWorkerItemDto>
            {
                new() { UserId = 301, ProductionOperationId = 1601, RoleType = "OPERATOR", AllocatedQuantity = 60m, IsActive = true },
                new() { UserId = 302, ProductionOperationId = 1601, RoleType = "OPERATOR", AllocatedQuantity = 40m, IsActive = true }
            }
        }), CancellationToken.None);
        Assert.True(okQuota.IsSuccess, okQuota.Message);

        var splitTasks = await db.BilletHeatingCharge.AsNoTracking().Where(b => b.ProductionOrderId == 1501 && !b.IsDelete).ToListAsync();
        Assert.Equal(2, splitTasks.Count);
        Assert.Contains(splitTasks, t => t.OperatorUserId == 301 && t.ClaimedByUserId == 301 && t.ChargeWeight == 60m);
        Assert.Contains(splitTasks, t => t.OperatorUserId == 302 && t.ClaimedByUserId == 302 && t.ChargeWeight == 40m);

        var userACharges = await new GetAllBilletHeatingChargesQueryHandler(db).Handle(new GetAllBilletHeatingChargesQuery(1, 1, null, FilterByUserId: 301), CancellationToken.None);
        Assert.Single(userACharges, x => x.ProductionOrderId == 1501);
        Assert.Equal(60m, userACharges.First(x => x.ProductionOrderId == 1501).ChargeWeight);
    }
    [Theory]
    [InlineData("unrelated")]
    [InlineData("plant")]
    [InlineData("inactive")]
    [InlineData("exhausted")]
    [InlineData("wrong-line")]
    [InlineData("wrong-status-group")]
    public async Task JobCard_RejectsInvalidIssueBeforePromotion(string scenario)
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedFlow2StatusesAsync(db);
        var (po, heat, _, _, card) = await SeedOrderWithOpsAndJobCardAsync(db, statuses);
        var now = DateTime.UtcNow;
        var status = statuses["MATERIAL_ISSUE:ISSUED"];
        if (scenario == "wrong-status-group") status.StatusGroup = "OTHER";
        db.MaterialRequest.Add(new Domain.Entities.Core.MaterialRequest
        {
            Id = 802, BranchId = 1, PlantId = 1, RequestNo = "MR-GATE", ProductionOrderId = po.Id,
            RequestedByUserId = 1, RequestDate = now, StatusId = 1, IsActive = true,
            CreatedBy = 1, CreatedOn = now, UpdatedBy = 1, UpdatedOn = now
        });
        db.MaterialIssue.Add(new Domain.Entities.Core.MaterialIssue
        {
            Id = 803, BranchId = 1, PlantId = scenario == "plant" ? 2 : 1, IssueNo = "MI-GATE",
            ProductionOrderId = po.Id, MaterialRequestId = scenario == "unrelated" ? 899 : 802,
            IssuedByUserId = 1, IssueDateTime = now, StatusId = status.Id, IsActive = true,
            CreatedBy = 1, CreatedOn = now, UpdatedBy = 1, UpdatedOn = now
        });
        db.MaterialIssueItem.Add(new MaterialIssueItem
        {
            Id = 804, MaterialIssueId = 803, LineNo = 1, ItemId = 201, RawMaterialLotId = 801,
            MaterialRequestItemId = scenario == "wrong-line" ? 999 : null,
            WarehouseId = 1, IssuedQuantity = 100m, UomId = 201, IsActive = scenario != "inactive",
            CreatedBy = 1, CreatedOn = now, UpdatedBy = 1, UpdatedOn = now
        });
        if (scenario == "exhausted")
            db.BilletHeatingChargeItem.Add(new BilletHeatingChargeItem
            {
                MaterialIssueItemId = 804, BilletHeatingChargeId = 900, AllocatedQuantity = 100,
                IsActive = true, CreatedBy = 1, CreatedOn = now, UpdatedBy = 1, UpdatedOn = now
            });
        await db.SaveChangesAsync();
        var result = await new UpdateJobCardCommandHandler(db).Handle(new UpdateJobCardCommand(new UpdateJobCardDto
        {
            Id = card.Id, BranchId = 1, PlantId = 1, ProductionOrderId = po.Id, JobCardNo = card.JobCardNo,
            StatusId = statuses["JOB_CARD:ASSIGNED"].Id, IsActive = true, UpdatedBy = 1,
            Workers = new() { new() { UserId = 301, ProductionOperationId = heat.Id, IsActive = true } }
        }), CancellationToken.None);
        Assert.False(result.IsSuccess);
        Assert.Equal("MATERIAL_NOT_ISSUED", result.ErrorCode);
        Assert.Equal($"Material is not issued for order: {po.ProductionOrderNo}", result.Message);
        Assert.Equal(statuses["JOB_CARD:DRAFT"].Id, (await db.JobCard.AsNoTracking().SingleAsync(c => c.Id == card.Id)).StatusId);
        Assert.False(await db.BilletHeatingCharge.AsNoTracking().AnyAsync());
    }
    [Fact]
    public async Task CompletedCutting_QueuesOutputOnce_ForLaterInspectionOnSameOrderLine()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedFlow2StatusesAsync(db);
        var (order, _, _, cutting, _) = await SeedOrderWithOpsAndJobCardAsync(db, statuses);
        var otherLine = new ProductionOrderItem
        {
            ProductionOrderId = order.Id, LineNo = 2, ItemId = 201, ProfileId = 201,
            AlloyId = 201, UomId = 201, IsActive = true
        };
        var inspection = new Domain.Entities.Core.ProcessMaster
        {
            BranchId = 1, ProcessCode = "QC", ProcessName = "Inspection", IsActive = true
        };
        db.ProductionOrderItem.Add(otherLine);
        db.ProcessMaster.Add(inspection);
        await db.SaveChangesAsync();

        ProductionOperation InspectionAt(int lineId, int sequence) => new()
        {
            BranchId = order.BranchId, PlantId = order.PlantId, ProductionOrderItemId = lineId,
            SequenceNo = sequence, ProcessId = inspection.Id, StatusId = cutting.StatusId, IsActive = true
        };
        var expected = InspectionAt(cutting.ProductionOrderItemId, cutting.SequenceNo + 2);
        db.ProductionOperation.AddRange(InspectionAt(otherLine.Id, cutting.SequenceNo + 1),
            InspectionAt(cutting.ProductionOrderItemId, cutting.SequenceNo - 1), expected);
        var log = new CuttingLog
        {
            BranchId = order.BranchId, PlantId = order.PlantId, ProductionOperationId = cutting.Id,
            MachineId = 201, IsFinalConfirmation = true, IsActive = true
        };
        db.CuttingLog.Add(log);
        await db.SaveChangesAsync();
        db.ProductionOperationOperator.Add(new ProductionOperationOperator
        {
            ProductionOperationId = expected.Id, UserId = 302, IsActive = true
        });
        db.CuttingLogItem.Add(new CuttingLogItem
        {
            CuttingLogId = log.Id, ProductionBatchId = 510, NoOfPieces = 20, OutputWeight = 90, IsActive = true
        });
        await db.SaveChangesAsync();

        await StageAutoGenerationHelper.TryGeneratePendingOutputAsync(db, cutting.Id, 301, CancellationToken.None);
        await StageAutoGenerationHelper.TryGeneratePendingOutputAsync(db, cutting.Id, 301, CancellationToken.None);

        var output = await db.ProductionOutput.AsNoTracking().SingleAsync(row => row.ProductionBatchId == 510);
        Assert.Equal(cutting.Id, output.ProductionOperationId);
        Assert.Equal(302, output.OperatorUserId);
        Assert.Equal(20m, output.Quantity);
        Assert.Equal(90m, output.Weight);
    }
}
