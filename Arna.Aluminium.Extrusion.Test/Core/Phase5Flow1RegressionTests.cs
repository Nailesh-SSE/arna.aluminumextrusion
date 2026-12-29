using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DieMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;
using Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Infrastructure.Services;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;
using UomEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Uom;
using AlloyEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Alloy;
using TemperEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Temper;
using ProcessRouteMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteMaster;
using WarehouseEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Warehouse;
using ItemMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ItemMaster;
using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;
using SalesOrderEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder;
using BillOfMaterialEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.BillOfMaterial;
using DieMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieMaster;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class Phase5Flow1RegressionTests
{
    private static async Task<Dictionary<string, StatusMasterEntity>> SeedStatusesAsync(ApplicationDbContext db)
    {
        var specs = new (string Group, string Code, string Name)[]
        {
            ("DIE", "ACTIVE", "Active"), ("DIE", "TRIAL", "Trial"), ("DIE", "WASHING", "Washing"),
            ("DIE", "BROKEN", "Broken"), ("DIE", "CORRECTION", "Correction"), ("DIE", "REPAIRING", "Repairing"),
            ("DIE_DEVELOPMENT", "PENDING", "Pending"), ("DIE_DEVELOPMENT", "CORRECTION", "Correction"),
            ("DIE_DEVELOPMENT", "COMPLETED", "Completed"), ("DIE_DEVELOPMENT", "APPROVED", "Approved"),
            ("DIE_PREPARATION", "PENDING", "Pending"), ("DIE_PREPARATION", "CORRECTION", "Correction"),
            ("DIE_PREPARATION", "WASHING", "Washing"), ("DIE_PREPARATION", "COMPLETED", "Completed"),
            ("DIE_PREPARATION", "APPROVED", "Approved"), ("DIE_PREPARATION", "BROKEN", "Broken"),
            ("DIE_TRIAL", "PENDING", "Pending"), ("DIE_TRIAL", "PASS", "Pass"),
            ("DIE_TRIAL", "APPROVED", "Approved"), ("DIE_TRIAL", "CORRECTION", "Correction"),
            ("DIE_TRIAL", "BROKEN", "Broken"), ("DIE_TRIAL", "RETRIAL", "Retrial"),
            ("TECHNICAL_REVIEW", "PENDING", "Pending"), ("TECHNICAL_REVIEW", "PASS", "Pass"),
            ("ORDER_ITEM", "PENDING_REVIEW", "Pending Review"), ("ORDER_ITEM", "FEASIBILITY_APPROVED", "Approved"),
            ("SALES_ORDER", "DRAFT", "Draft"), ("SALES_ORDER", "IN_PRODUCTION", "In Production"),
            ("PRODUCTION_ORDER", "PENDING", "Pending"), ("PRODUCTION_ORDER", "DRAFT", "Draft"),
            ("PRODUCTION_ORDER", "RELEASED", "Released"),
            ("BOM_STATUS", "APPROVED", "Approved"),
            ("LOT_STATUS", "ACTIVE", "Active"), ("LOT_STATUS", "CONSUMED", "Consumed"),
            ("MATERIAL_RESERVATION", "PENDING", "Pending"), ("MATERIAL_RESERVATION", "RESERVED", "Reserved"),
            ("MATERIAL_RESERVATION", "FULFILLED", "Fulfilled"), ("MATERIAL_RESERVATION", "CANCELLED", "Cancelled"),
            ("MATERIAL_REQUEST", "PENDING", "Pending"), ("MATERIAL_REQUEST", "SUBMITTED", "Submitted"),
            ("MATERIAL_REQUEST", "APPROVED", "Approved"), ("MATERIAL_REQUEST", "PARTIALLY_ISSUED", "Partially Issued"),
            ("MATERIAL_REQUEST", "COMPLETED", "Completed"),
            ("MATERIAL_ISSUE", "PENDING", "Pending"), ("MATERIAL_ISSUE", "ISSUED", "Issued"),
            ("MATERIAL_ISSUE", "COMPLETED", "Completed")
        };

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

    private static IWorkflowGuardService Guard(ApplicationDbContext db)
        => new WorkflowGuardService(db, new StatusLookupService(db, new MemoryCache(new MemoryCacheOptions())));

    private static IStatusLookupService Lookup(ApplicationDbContext db)
        => new StatusLookupService(db, new MemoryCache(new MemoryCacheOptions()));

    [Fact]
    public async Task WashingAndBrokenDuringWashing_ReopenWithStaleFlag_SucceedsAndQueuesRetrial()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedStatusesAsync(db);

        db.ProfileMaster.Add(new ProfileMasterEntity { Id = 1, BranchId = 1, ItemId = 1, ProfileCode = "PF-W5", ProfileName = "Wash Profile", AlloyId = 1, StandardLengthMm = 3600m, IsActive = true });
        var die = new DieMasterEntity
        {
            BranchId = 1, PlantId = 1, DieCode = "DIE-W5", DieName = "Wash Recovery Die",
            ProfileId = 1, CavityCount = 1, StatusId = s["DIE:ACTIVE"].Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.DieMaster.Add(die);
        await db.SaveChangesAsync();

        // 1. DieMaster -> WASHING auto-creates DiePreparation in WASHING
        var dmRes = await new UpdateDieMasterCommandHandler(db).Handle(new UpdateDieMasterCommand(new UpdateDieMasterDto
        {
            Id = die.Id, BranchId = 1, PlantId = 1, DieCode = die.DieCode, DieName = die.DieName,
            ProfileId = 1, CavityCount = 1, StatusId = s["DIE:WASHING"].Id, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(dmRes.IsSuccess, dmRes.Message);

        var prep = await db.DiePreparation.FirstAsync(p => p.DieId == die.Id);
        Assert.Equal(s["DIE_PREPARATION:WASHING"].Id, prep.StatusId);

        // 2. Normal washing completion returns DieMaster to ACTIVE without creating DieTrial
        var normalWashRes = await new UpdateDiePreparationCommandHandler(db, Guard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = prep.Id, BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = prep.PreparationNo,
            PreparedByUserId = 1, WorkDescription = "Caustic wash completed cleanly", StartDate = prep.StartDate,
            PreparationType = "CLEANING", StatusId = s["DIE_PREPARATION:COMPLETED"].Id,
            HasReadyForTrial = false, IsBrokenDuringWashing = false, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(normalWashRes.IsSuccess);
        Assert.Equal(s["DIE:ACTIVE"].Id, (await db.DieMaster.AsNoTracking().FirstAsync(d => d.Id == die.Id)).StatusId);
        Assert.Equal(0, await db.DieTrial.CountAsync(t => t.DieId == die.Id));

        // 3. Re-enter WASHING, then break during washing
        await new UpdateDieMasterCommandHandler(db).Handle(new UpdateDieMasterCommand(new UpdateDieMasterDto
        {
            Id = die.Id, BranchId = 1, PlantId = 1, DieCode = die.DieCode, DieName = die.DieName,
            ProfileId = 1, CavityCount = 1, StatusId = s["DIE:WASHING"].Id, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);

        var washPrep2 = await db.DiePreparation.OrderByDescending(p => p.Id).FirstAsync(p => p.DieId == die.Id);
        Assert.Equal(s["DIE_PREPARATION:WASHING"].Id, washPrep2.StatusId);

        // HasReadyForTrial MUST be blocked while WASHING
        var blockedReady = await new UpdateDiePreparationCommandHandler(db, Guard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = washPrep2.Id, BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = washPrep2.PreparationNo,
            PreparedByUserId = 1, WorkDescription = "Blocked", StartDate = washPrep2.StartDate,
            PreparationType = "CLEANING", StatusId = washPrep2.StatusId, HasReadyForTrial = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.False(blockedReady.IsSuccess);

        var breakRes = await new UpdateDiePreparationCommandHandler(db, Guard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = washPrep2.Id, BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = washPrep2.PreparationNo,
            PreparedByUserId = 1, WorkDescription = "Cracked during bath", StartDate = washPrep2.StartDate,
            PreparationType = "CLEANING", StatusId = washPrep2.StatusId,
            IsBrokenDuringWashing = true, BreakdownReason = "Cavitation crack", SendToRepair = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(breakRes.IsSuccess);

        var brokenPrep = await db.DiePreparation.AsNoTracking().FirstAsync(p => p.Id == washPrep2.Id);
        var brokenDie = await db.DieMaster.AsNoTracking().FirstAsync(d => d.Id == die.Id);
        Assert.Equal(s["DIE_PREPARATION:BROKEN"].Id, brokenPrep.StatusId);
        Assert.Equal(s["DIE:BROKEN"].Id, brokenDie.StatusId);
        Assert.True(brokenPrep.IsBrokenDuringWashing);

        // Seed existing DieTrial to verify BROKEN -> RETRIAL transition with flags reset
        var priorTrial = new Domain.Entities.Core.DieTrial
        {
            BranchId = 1, PlantId = 1, TrialNo = "DT-W5", DieId = die.Id, DiePreparationId = brokenPrep.Id,
            TrialDate = DateTime.UtcNow, PerformedByUserId = 1, ResultStatusId = s["DIE_TRIAL:PASS"].Id,
            HasPass = true, IsDieBroken = true, CorrectionRequired = true, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.DieTrial.Add(priorTrial);
        await db.SaveChangesAsync();

        // 4. Critical Recovery Regression: Reopen BROKEN prep WITH stale dto.IsBrokenDuringWashing = true AND HasReadyForTrial = true
        var recoverRes = await new UpdateDiePreparationCommandHandler(db, Guard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = brokenPrep.Id, BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = brokenPrep.PreparationNo,
            PreparedByUserId = 1, WorkDescription = "Welded & polished", StartDate = brokenPrep.StartDate,
            PreparationType = brokenPrep.PreparationType, StatusId = brokenPrep.StatusId,
            IsBrokenDuringWashing = true, // stale flag from DB
            HasReadyForTrial = true,
            IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(recoverRes.IsSuccess, recoverRes.Message);

        var recoveredPrep = await db.DiePreparation.AsNoTracking().FirstAsync(p => p.Id == brokenPrep.Id);
        var trialAfterRecover = await db.DieTrial.AsNoTracking().FirstAsync(t => t.Id == priorTrial.Id);
        Assert.Equal(s["DIE_PREPARATION:COMPLETED"].Id, recoveredPrep.StatusId);
        Assert.Equal(s["DIE_TRIAL:RETRIAL"].Id, trialAfterRecover.ResultStatusId);
        Assert.False(trialAfterRecover.HasPass);
        Assert.False(trialAfterRecover.IsDieBroken);
        Assert.False(trialAfterRecover.CorrectionRequired);
    }

    [Fact]
    public async Task ProductionOrderSave_AutoCreatesPendingMaterialReservationAndRequest_AndSplit100To70ThenReReserve30Succeeds()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedStatusesAsync(db);
        var lookup = Lookup(db);

        db.Uom.Add(new UomEntity { BranchId = 1, UomCode = "PCS", UomName = "Pieces", IsActive = true });
        db.Alloy.Add(new AlloyEntity { BranchId = 1, AlloyCode = "6063", AlloyName = "6063", IsActive = true });
        db.Temper.Add(new TemperEntity { BranchId = 1, TemperCode = "T6", TemperName = "T6", IsActive = true });
        db.Warehouse.Add(new WarehouseEntity { BranchId = 1, PlantId = 1, WarehouseCode = "WH-1", WarehouseName = "Main", IsActive = true });
        db.ProcessRouteMaster.Add(new ProcessRouteMasterEntity { BranchId = 1, RouteCode = "RT-1", RouteName = "Std", IsActive = true });
        db.ItemMaster.AddRange(
            new ItemMasterEntity { Id = 10, BranchId = 1, ItemCode = "FG-1", ItemName = "Extruded Profile", ItemType = "FINISHED", UomId = 1, IsActive = true },
            new ItemMasterEntity { Id = 11, BranchId = 1, ItemCode = "RM-BIL", ItemName = "6063 Billet", ItemType = "RAW_MATERIAL", UomId = 1, IsActive = true }
        );
        await db.SaveChangesAsync();

        var bom = new BillOfMaterialEntity
        {
            BranchId = 1, PlantId = 1, BOMCode = "BOM-100", BOMName = "Billet BOM",
            ParentItemId = 10, ProfileId = 1, BaseQuantity = 1, BaseUomId = 1, StatusId = s["BOM_STATUS:APPROVED"].Id,
            IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.BillOfMaterial.Add(bom);
        await db.SaveChangesAsync();
        db.BillOfMaterialItem.Add(new BillOfMaterialItem
        {
            BillOfMaterialId = bom.Id, LineNo = 1, ComponentItemId = 11, QuantityPerBase = 1m, UomId = 1, IsActive = true
        });

        var lot1 = new RawMaterialLot
        {
            BranchId = 1, PlantId = 1, LotNumber = "LOT-A70", ItemId = 11, AlloyId = 1,
            ReceivedPieces = 70, CurrentPieces = 70, ReceivedWeightKg = 700, CurrentWeightKg = 700,
            StatusId = s["LOT_STATUS:ACTIVE"].Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.RawMaterialLot.Add(lot1);
        await db.SaveChangesAsync();

        var stock1 = new StockBalance
        {
            BranchId = 1, PlantId = 1, WarehouseId = 1, ItemId = 11, RawMaterialLotId = lot1.Id,
            Quantity = 70, WeightKg = 700, ReservedQuantity = 0, UomId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.StockBalance.Add(stock1);
        await db.SaveChangesAsync();

        // 1. Create Production Order (100 pcs) -> Pending MaterialRequest + Pending MaterialReservation auto-created without deducting stock
        var poRes = await new CreateProductionOrderCommandHandler(db, lookup).Handle(new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = 1, PlantId = 1, ProductionOrderNo = "PO-SPLIT-100", OrderType = "MAKE_TO_ORDER",
            StatusId = s["PRODUCTION_ORDER:DRAFT"].Id, IsActive = true, CreatedBy = 1,
            Items = new List<CreateProductionOrderItemDto>
            {
                new() { LineNo = 1, ItemId = 10, ProfileId = 1, AlloyId = 1, TemperId = 1, PlannedQuantity = 100m, UomId = 1, BOMId = bom.Id, ProcessRouteId = 1, IsActive = true }
            }
        }), CancellationToken.None);
        Assert.True(poRes.IsSuccess, poRes.Message);

        var mrInitial = await db.MaterialRequest.FirstOrDefaultAsync(r => r.ProductionOrderId == poRes.Data);
        Assert.NotNull(mrInitial);
        var mriInitial = await db.MaterialRequestItem.FirstAsync(i => i.MaterialRequestId == mrInitial!.Id);
        Assert.Equal(100m, mriInitial.RequestedQuantity);

        var pendingRes = await db.MaterialReservation.FirstOrDefaultAsync(r => r.MaterialRequestItemId == mriInitial.Id);
        Assert.NotNull(pendingRes);
        Assert.Equal(s["MATERIAL_RESERVATION:PENDING"].Id, pendingRes!.StatusId);
        Assert.Equal(0m, pendingRes.ReservedQuantity);
        Assert.Equal(0m, (await db.StockBalance.AsNoTracking().FirstAsync(x => x.Id == stock1.Id)).ReservedQuantity);

        // 2. Reserve with 70 available out of 100 -> splits into 70 Reserved + 30 Pending in BOTH Reservation & Request
        var alloc70 = await new AutoAllocateMaterialReservationCommandHandler(db).Handle(
            new AutoAllocateMaterialReservationCommand(mriInitial.Id, 1, 1, 1), CancellationToken.None);
        Assert.True(alloc70.IsSuccess, alloc70.Message);

        var reqsAfter70 = await db.MaterialRequest.AsNoTracking().Where(r => r.ProductionOrderId == poRes.Data).OrderBy(r => r.Id).ToListAsync();
        Assert.Equal(2, reqsAfter70.Count);
        var req70 = reqsAfter70[0];
        var req30 = reqsAfter70[1];
        Assert.Equal(s["MATERIAL_REQUEST:APPROVED"].Id, req70.StatusId);
        Assert.Equal(s["MATERIAL_REQUEST:PENDING"].Id, req30.StatusId);

        var mri30 = await db.MaterialRequestItem.FirstAsync(i => i.MaterialRequestId == req30.Id);
        Assert.Equal(30m, mri30.RequestedQuantity);

        var pendingRes30 = await db.MaterialReservation.AsNoTracking().FirstOrDefaultAsync(r => r.MaterialRequestItemId == mri30.Id);
        Assert.NotNull(pendingRes30);
        Assert.Equal(s["MATERIAL_RESERVATION:PENDING"].Id, pendingRes30!.StatusId);

        // 3. Replenish 30 pcs in stock and reserve the 30 Pending split -> MUST succeed (verifies reservedSum fix!)
        var lot2 = new RawMaterialLot
        {
            BranchId = 1, PlantId = 1, LotNumber = "LOT-B30", ItemId = 11, AlloyId = 1,
            ReceivedPieces = 30, CurrentPieces = 30, ReceivedWeightKg = 300, CurrentWeightKg = 300,
            StatusId = s["LOT_STATUS:ACTIVE"].Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.RawMaterialLot.Add(lot2);
        await db.SaveChangesAsync();
        db.StockBalance.Add(new StockBalance
        {
            BranchId = 1, PlantId = 1, WarehouseId = 1, ItemId = 11, RawMaterialLotId = lot2.Id,
            Quantity = 30, WeightKg = 300, ReservedQuantity = 0, UomId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var alloc30 = await new AutoAllocateMaterialReservationCommandHandler(db).Handle(
            new AutoAllocateMaterialReservationCommand(mri30.Id, 1, 1, 1), CancellationToken.None);
        Assert.True(alloc30.IsSuccess, alloc30.Message);

        var updatedReq30 = await db.MaterialRequest.AsNoTracking().FirstAsync(r => r.Id == req30.Id);
        Assert.Equal(s["MATERIAL_REQUEST:APPROVED"].Id, updatedReq30.StatusId);
        Assert.Equal(30m, (await db.MaterialReservation.AsNoTracking().Where(r => r.MaterialRequestItemId == mri30.Id && r.StatusId == s["MATERIAL_RESERVATION:RESERVED"].Id).SumAsync(r => r.ReservedQuantity)));
    }
}
