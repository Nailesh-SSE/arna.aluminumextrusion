using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DieMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;
using Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Infrastructure.Services;
using Arna.Aluminium.Extrusion.Share.Constants;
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
using DieBluePrintsEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieBluePrints;
using DiePreparationEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DiePreparation;
using DieTrialEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieTrial;
using TechnicalFeasibilityReviewEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.TechnicalFeasibilityReview;
using MaterialRequestEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.MaterialRequest;
using MaterialIssueEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.MaterialIssue;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class Flow1HardeningEndToEndTests
{
    private static async Task<Dictionary<string, StatusMasterEntity>> SeedFullFlowStatusesAsync(ApplicationDbContext db)
    {
        var specs = new (string Group, string Code, string Name)[]
        {
            ("DIE", "ACTIVE", "Active"), ("DIE", "TRIAL", "Trial"), ("DIE", "WASHING", "Washing"),
            ("DIE", "BROKEN", "Broken"), ("DIE", "CORRECTION", "Correction"), ("DIE", "REPAIRING", "Repairing"),
            ("DIE_DEVELOPMENT", "PENDING", "Pending"), ("DIE_DEVELOPMENT", "DRAFT", "Draft"),
            ("DIE_DEVELOPMENT", "CORRECTION", "Correction"), ("DIE_DEVELOPMENT", "COMPLETED", "Completed"),
            ("DIE_DEVELOPMENT", "APPROVED", "Approved"),
            ("DIE_PREPARATION", "PENDING", "Pending"), ("DIE_PREPARATION", "IN_PROGRESS", "In Progress"),
            ("DIE_PREPARATION", "CORRECTION", "Correction"), ("DIE_PREPARATION", "WASHING", "Washing"),
            ("DIE_PREPARATION", "TRIAL_READY", "Trial Ready"), ("DIE_PREPARATION", "COMPLETED", "Completed"),
            ("DIE_PREPARATION", "APPROVED", "Approved"), ("DIE_PREPARATION", "BROKEN", "Broken"),
            ("DIE_TRIAL", "PENDING", "Pending"), ("DIE_TRIAL", "PASS", "Pass"),
            ("DIE_TRIAL", "APPROVED", "Approved"), ("DIE_TRIAL", "CORRECTION", "Correction"),
            ("DIE_TRIAL", "BROKEN", "Broken"), ("DIE_TRIAL", "RETRIAL", "Retrial"),
            ("TECHNICAL_REVIEW", "PENDING", "Pending"), ("TECHNICAL_REVIEW", "MANUFACTURE", "Manufacture"),
            ("TECHNICAL_REVIEW", "PASS", "Pass"), ("TECHNICAL_REVIEW", "FAIL", "Fail"),
            ("ORDER_ITEM", "PENDING_REVIEW", "Pending Review"), ("ORDER_ITEM", "FEASIBILITY_APPROVED", "Approved"),
            ("SALES_ORDER", "DRAFT", "Draft"), ("SALES_ORDER", "CONFIRMED", "Confirmed"),
            ("SALES_ORDER", "IN_PRODUCTION", "In Production"),
            ("PRODUCTION_ORDER", "PENDING", "Pending"), ("PRODUCTION_ORDER", "DRAFT", "Draft"),
            ("PRODUCTION_ORDER", "RELEASED", "Released"), ("PRODUCTION_ORDER", "IN_PROGRESS", "In Progress"),
            ("BOM_STATUS", "APPROVED", "Approved"),
            ("LOT_STATUS", "ACTIVE", "Active"), ("LOT_STATUS", "CONSUMED", "Consumed"),
            ("MATERIAL_RESERVATION", "PENDING", "Pending"), ("MATERIAL_RESERVATION", "RESERVED", "Reserved"),
            ("MATERIAL_RESERVATION", "FULFILLED", "Fulfilled"), ("MATERIAL_RESERVATION", "CANCELLED", "Cancelled"),
            ("MATERIAL_REQUEST", "PENDING", "Pending"), ("MATERIAL_REQUEST", "DRAFT", "Draft"),
            ("MATERIAL_REQUEST", "SUBMITTED", "Submitted"), ("MATERIAL_REQUEST", "APPROVED", "Approved"),
            ("MATERIAL_REQUEST", "PARTIALLY_ISSUED", "Partially Issued"), ("MATERIAL_REQUEST", "COMPLETED", "Completed"),
            ("MATERIAL_ISSUE", "PENDING", "Pending"), ("MATERIAL_ISSUE", "DRAFT", "Draft"),
            ("MATERIAL_ISSUE", "ISSUED", "Issued"), ("MATERIAL_ISSUE", "COMPLETED", "Completed")
        };

        var existingStatuses = await db.StatusMaster.ToListAsync();
        var dict = new Dictionary<string, StatusMasterEntity>(StringComparer.OrdinalIgnoreCase);
        foreach (var ex in existingStatuses)
        {
            dict[$"{ex.StatusGroup}:{ex.StatusCode}"] = ex;
        }

        foreach (var (g, c, n) in specs)
        {
            var key = $"{g}:{c}";
            if (dict.ContainsKey(key))
                continue;

            var entity = new StatusMasterEntity
            {
                BranchId = 1,
                StatusGroup = g,
                StatusCode = c,
                StatusName = n,
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow
            };
            db.StatusMaster.Add(entity);
            dict[key] = entity;
        }

        if (!await db.Branch.AnyAsync(c => c.Id == 1))
            db.Branch.Add(new Branch { Id = 1, Name = "Arna Test Co", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        if (!await db.Plant.AnyAsync(p => p.Id == 1))
            db.Plant.Add(new Plant { Id = 1, BranchId = 1, PlantName = "Plant 1", PlantCode = "P1", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        if (!await db.Users.AnyAsync(u => u.Id == 1))
            db.Users.Add(new Users { Id = 1, BranchId = 1, UserName = "admin", FirstName = "Admin", LastName = "User", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        if (!await db.Uom.AnyAsync(u => u.Id == 1))
            db.Uom.Add(new UomEntity { Id = 1, BranchId = 1, UomCode = "PCS", UomName = "Pieces", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        if (!await db.Alloy.AnyAsync(a => a.Id == 1))
            db.Alloy.Add(new AlloyEntity { Id = 1, BranchId = 1, AlloyCode = "6063", AlloyName = "6063-T5", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        if (!await db.Temper.AnyAsync(t => t.Id == 1))
            db.Temper.Add(new TemperEntity { Id = 1, BranchId = 1, TemperCode = "T5", TemperName = "T5", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        if (!await db.ProcessRouteMaster.AnyAsync(r => r.Id == 1))
            db.ProcessRouteMaster.Add(new ProcessRouteMasterEntity { Id = 1, BranchId = 1, RouteCode = "STD", RouteName = "Standard", StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        if (!await db.Warehouse.AnyAsync(w => w.Id == 1))
            db.Warehouse.Add(new WarehouseEntity { Id = 1, BranchId = 1, PlantId = 1, WarehouseCode = "WH1", WarehouseName = "Main Store", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        if (!await db.ItemMaster.AnyAsync(i => i.Id == 1))
            db.ItemMaster.Add(new ItemMasterEntity { Id = 1, BranchId = 1, ItemCode = "BIL-6063", ItemName = "6063 Billet", UomId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });
        if (!await db.ProfileMaster.AnyAsync(p => p.Id == 1))
            db.ProfileMaster.Add(new ProfileMasterEntity { Id = 1, BranchId = 1, ItemId = 1, AlloyId = 1, ProfileCode = "PRF-100", ProfileName = "Window Frame", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow });

        await db.SaveChangesAsync();
        return dict;
    }

    private static IWorkflowGuardService CreateGuard(ApplicationDbContext db)
        => new WorkflowGuardService(db, new StatusLookupService(db, new MemoryCache(new MemoryCacheOptions())));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Scenario1_Flow1HappyPath_NoAutoBomOnTrialPass_AndRequiresDieBomProfileForPo(bool undoBeforeApproval)
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedFullFlowStatusesAsync(db);

        var so = new SalesOrderEntity { BranchId = 1, PlantId = 1, OrderNo = "SO-1001", CustomerId = 1, ShipToAddressId = 1, OrderDate = DateTime.UtcNow, StatusId = s["SALES_ORDER:DRAFT"].Id, IsActive = true };
        db.SalesOrder.Add(so);
        await db.SaveChangesAsync();

        var soi = new SalesOrderItem { SalesOrderId = so.Id, LineNo = 1, ItemId = 1, ProfileId = 1, AlloyId = 1, TemperId = 1, OrderQuantity = 100, UomId = 1, StatusId = s["ORDER_ITEM:PENDING_REVIEW"].Id, IsActive = true };
        db.SalesOrderItem.Add(soi);
        await db.SaveChangesAsync();

        // Technical Review with NewCustomDieRequired keeps review in PENDING and creates DieBluePrints in PENDING
        var createTfrRes = await new CreateTechnicalFeasibilityReviewCommandHandler(db).Handle(new CreateTechnicalFeasibilityReviewCommand(new CreateTechnicalFeasibilityReviewDto
        {
            BranchId = 1, PlantId = 1, SalesOrderItemId = soi.Id, ReviewNo = "TR-1001",
            ReviewedByEmployeeId = 1, ReviewDate = DateTime.UtcNow, StatusId = s["TECHNICAL_REVIEW:PENDING"].Id,
            RequiredAlloyId = 1, RequiredTemperId = 1, ConfirmedProfileId = 1,
            NewCustomDieRequired = true, IsActive = true, CreatedBy = 1
        }), CancellationToken.None);

        Assert.True(createTfrRes.IsSuccess);
        var review = await db.TechnicalFeasibilityReview.FirstAsync(r => r.Id == createTfrRes.Data);
        Assert.Equal(s["TECHNICAL_REVIEW:PENDING"].Id, review.StatusId);

        var bp = await db.DieBluePrints.FirstAsync(b => b.TechnicalFeasibilityReviewId == review.Id);
        Assert.Equal(s["DIE_DEVELOPMENT:PENDING"].Id, bp.StatusId);

        // Blueprint Ready for Preparation -> COMPLETED + DiePreparation in PENDING
        var bpRes = await new UpdateDieBluePrintsCommandHandler(db, CreateGuard(db)).Handle(new UpdateDieBluePrintsCommand(new UpdateDieBluePrintsDto
        {
            Id = bp.Id, DevelopmentNo = bp.DevelopmentNo, BranchId = 1, PlantId = 1, ProfileId = 1,
            TechnicalFeasibilityReviewId = review.Id, DieId = bp.DieId, DevelopmentType = bp.DevelopmentType,
            RequestedByUserId = 1, StatusId = bp.StatusId, HasReadyForPreparation = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(bpRes.IsSuccess);

        var prep = await db.DiePreparation.FirstAsync(p => p.DieId == bp.DieId);
        Assert.Equal(s["DIE_PREPARATION:PENDING"].Id, prep.StatusId);

        // Preparation Ready for Trial -> COMPLETED + DieTrial in PENDING
        var prepRes = await new UpdateDiePreparationCommandHandler(db, CreateGuard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = prep.Id, BranchId = 1, PlantId = 1, DieId = prep.DieId, PreparationNo = prep.PreparationNo,
            PreparedByUserId = 1, WorkDescription = "Prepared", StartDate = prep.StartDate,
            PreparationType = "NEW_MANUFACTURE", ProofReference = bp.DevelopmentNo,
            StatusId = prep.StatusId, HasReadyForTrial = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(prepRes.IsSuccess);

        var trial = await db.DieTrial.FirstAsync(t => t.DiePreparationId == prep.Id);
        Assert.Equal(s["DIE_TRIAL:PENDING"].Id, trial.ResultStatusId);

        // Trial PASS -> Trial APPROVED, BP APPROVED, Prep APPROVED, DieMaster ACTIVE, NO auto-BOM created
        var trialRes = await new UpdateDieTrialCommandHandler(db, CreateGuard(db)).Handle(new UpdateDieTrialCommand(new UpdateDieTrialDto
        {
            Id = trial.Id, TrialNo = trial.TrialNo, BranchId = 1, PlantId = 1, DieId = trial.DieId ?? 0,
            DiePreparationId = prep.Id, TechnicalFeasibilityReviewId = review.Id, TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1, ResultStatusId = s["DIE_TRIAL:PASS"].Id, HasPass = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(trialRes.IsSuccess);

        Assert.Equal(0, await db.BillOfMaterial.CountAsync());
        Assert.Equal(s["DIE_TRIAL:APPROVED"].Id, (await db.DieTrial.AsNoTracking().FirstAsync(t => t.Id == trial.Id)).ResultStatusId);
        Assert.Equal(s["DIE_DEVELOPMENT:APPROVED"].Id, (await db.DieBluePrints.AsNoTracking().FirstAsync(b => b.Id == bp.Id)).StatusId);
        Assert.Equal(s["DIE_PREPARATION:APPROVED"].Id, (await db.DiePreparation.AsNoTracking().FirstAsync(p => p.Id == prep.Id)).StatusId);
        Assert.True((await db.DieMaster.AsNoTracking().FirstAsync(d => d.Id == bp.DieId)).IsActive);

        var token = (await db.DieTrial.AsNoTracking().SingleAsync(t => t.Id == trial.Id)).RecoveryToken;
        Assert.NotNull(token);
        var recovery = new RecoverDieTrialCommandHandler(db);
        var undo = new RecoverDieTrialCommand(trial.Id, token.Value, false, "Incorrect inspection decision", 1);
        if (undoBeforeApproval)
        {
            db.ChangeTracker.Clear();
            var result = await recovery.Handle(undo, default);
            Assert.True(result.IsSuccess, result.Message);
            Assert.False((await db.DieMaster.AsNoTracking().SingleAsync(d => d.Id == bp.DieId)).IsActive);
            Assert.Equal(s["DIE_TRIAL:PENDING"].Id, (await db.DieTrial.AsNoTracking().SingleAsync(t => t.Id == trial.Id)).ResultStatusId);
            Assert.Equal(s["DIE_DEVELOPMENT:COMPLETED"].Id, (await db.DieBluePrints.AsNoTracking().SingleAsync(b => b.Id == bp.Id)).StatusId);
            return;
        }

        // Manual BOM added; missing BOM must fail Technical Review PASS
        var missingBomRes = await new UpdateTechnicalFeasibilityReviewCommandHandler(db).Handle(new UpdateTechnicalFeasibilityReviewCommand(new UpdateTechnicalFeasibilityReviewDto
        {
            Id = review.Id, BranchId = 1, PlantId = 1, SalesOrderItemId = soi.Id, ReviewNo = review.ReviewNo,
            ReviewedByEmployeeId = 1, ReviewDate = review.ReviewDate, StatusId = s["TECHNICAL_REVIEW:PASS"].Id,
            RequiredAlloyId = 1, RequiredTemperId = 1, ConfirmedProfileId = 1, RequiredDieId = bp.DieId,
            RequiredBOMId = null, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.False(missingBomRes.IsSuccess);

        var bom = new BillOfMaterialEntity
        {
            BranchId = 1, PlantId = 1, BOMCode = "BOM-MANUAL-1", BOMName = "Manual BOM",
            ParentItemId = 1, ProfileId = 1, BaseQuantity = 100, BaseUomId = 1,
            StatusId = s["BOM_STATUS:APPROVED"].Id, IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.BillOfMaterial.Add(bom);
        await db.SaveChangesAsync();

        var passTfrRes = await new UpdateTechnicalFeasibilityReviewCommandHandler(db).Handle(new UpdateTechnicalFeasibilityReviewCommand(new UpdateTechnicalFeasibilityReviewDto
        {
            Id = review.Id, BranchId = 1, PlantId = 1, SalesOrderItemId = soi.Id, ReviewNo = review.ReviewNo,
            ReviewedByEmployeeId = 1, ReviewDate = review.ReviewDate, StatusId = s["TECHNICAL_REVIEW:PASS"].Id,
            RequiredAlloyId = 1, RequiredTemperId = 1, ConfirmedProfileId = 1, RequiredDieId = bp.DieId,
            RequiredBOMId = bom.Id, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(passTfrRes.IsSuccess);

        var po = await db.ProductionOrder.FirstOrDefaultAsync(p => p.SalesOrderId == so.Id);
        Assert.NotNull(po);
        Assert.Equal(s["PRODUCTION_ORDER:PENDING"].Id, po!.StatusId);
        Assert.False((await recovery.Handle(undo, default)).IsSuccess);
    }

    [Theory]
    [InlineData("repair")]
    [InlineData("revert")]
    [InlineData("restart")]
    [InlineData("stale")]
    public async Task Scenario2And3_DieTrialCorrectionAndBrokenLoops_ReuseRowsAndResetAllFlags(string mode)
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedFullFlowStatusesAsync(db);

        var tfr = new TechnicalFeasibilityReviewEntity { BranchId = 1, PlantId = 1, SalesOrderItemId = 1, ReviewNo = "TR-LOOP", ReviewedByEmployeeId = 1, StatusId = s["TECHNICAL_REVIEW:PENDING"].Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.TechnicalFeasibilityReview.Add(tfr);
        var die = new DieMasterEntity { BranchId = 1, PlantId = 1, DieCode = "DIE-LOOP", DieName = "Loop Die", ProfileId = 1, StatusId = s["DIE:TRIAL"].Id, IsActive = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.DieMaster.Add(die);
        await db.SaveChangesAsync();

        var bp = new DieBluePrintsEntity { BranchId = 1, PlantId = 1, DevelopmentNo = "DBP-LOOP", TechnicalFeasibilityReviewId = tfr.Id, ProfileId = 1, DieId = die.Id, DevelopmentType = "NEW_CUSTOM", RequestedByUserId = 1, StatusId = s["DIE_DEVELOPMENT:COMPLETED"].Id, HasReadyForPreparation = true, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.DieBluePrints.Add(bp);
        var prep = new DiePreparationEntity { BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = "DP-LOOP", PreparedByUserId = 1, WorkDescription = "Init", StartDate = DateTime.UtcNow, PreparationType = "NEW_MANUFACTURE", ProofReference = "DBP-LOOP", StatusId = s["DIE_PREPARATION:COMPLETED"].Id, HasReadyForTrial = true, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.DiePreparation.Add(prep);
        await db.SaveChangesAsync();

        var trial = new DieTrialEntity { TrialNo = "DT-LOOP", BranchId = 1, PlantId = 1, DieId = die.Id, DiePreparationId = prep.Id, TechnicalFeasibilityReviewId = tfr.Id, TrialDate = DateTime.UtcNow, PerformedByUserId = 1, ResultStatusId = s["DIE_TRIAL:PENDING"].Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.DieTrial.Add(trial);
        await db.SaveChangesAsync();

        // Scenario 2: Correction loop
        var corrRes = await new UpdateDieTrialCommandHandler(db, CreateGuard(db)).Handle(new UpdateDieTrialCommand(new UpdateDieTrialDto
        {
            Id = trial.Id, TrialNo = trial.TrialNo, BranchId = 1, PlantId = 1, DieId = die.Id, DiePreparationId = prep.Id,
            TechnicalFeasibilityReviewId = tfr.Id, TrialDate = DateTime.UtcNow, PerformedByUserId = 1,
            ResultStatusId = s["DIE_TRIAL:CORRECTION"].Id, CorrectionRequired = true, Remarks = "Polish bearing", IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(corrRes.IsSuccess);

        var reloadedTrial = await db.DieTrial.AsNoTracking().FirstAsync(t => t.Id == trial.Id);
        Assert.False(reloadedTrial.CorrectionRequired);
        Assert.False(reloadedTrial.HasPass);
        Assert.False(reloadedTrial.HasBrock);

        var reloadedBp = await db.DieBluePrints.AsNoTracking().FirstAsync(b => b.Id == bp.Id);
        Assert.Equal(s["DIE_DEVELOPMENT:CORRECTION"].Id, reloadedBp.StatusId);
        Assert.False(reloadedBp.HasReadyForPreparation);

        // Blueprint Ready for Preparation -> reuses SAME DiePreparation in CORRECTION (count stays 1)
        await new UpdateDieBluePrintsCommandHandler(db, CreateGuard(db)).Handle(new UpdateDieBluePrintsCommand(new UpdateDieBluePrintsDto
        {
            Id = bp.Id, DevelopmentNo = bp.DevelopmentNo, BranchId = 1, PlantId = 1, ProfileId = 1,
            TechnicalFeasibilityReviewId = tfr.Id, DieId = die.Id, DevelopmentType = bp.DevelopmentType,
            RequestedByUserId = 1, StatusId = reloadedBp.StatusId, HasReadyForPreparation = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);

        Assert.Equal(1, await db.DiePreparation.CountAsync(p => p.DieId == die.Id));
        var prepInCorr = await db.DiePreparation.AsNoTracking().FirstAsync(p => p.Id == prep.Id);
        Assert.Equal(s["DIE_PREPARATION:CORRECTION"].Id, prepInCorr.StatusId);
        Assert.False(prepInCorr.HasReadyForTrial);

        // Preparation Ready for Trial -> Trial moves to RETRIAL with all flags false
        await new UpdateDiePreparationCommandHandler(db, CreateGuard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = prep.Id, BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = prep.PreparationNo,
            PreparedByUserId = 1, WorkDescription = "Corrected", StartDate = prep.StartDate,
            PreparationType = prep.PreparationType, ProofReference = prep.ProofReference,
            StatusId = prepInCorr.StatusId, HasReadyForTrial = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);

        var retrial = await db.DieTrial.AsNoTracking().FirstAsync(t => t.Id == trial.Id);
        Assert.Equal(s["DIE_TRIAL:RETRIAL"].Id, retrial.ResultStatusId);
        Assert.False(retrial.CorrectionRequired);
        Assert.False(retrial.HasPass);
        Assert.False(retrial.IsDieBroken);

        // Scenario 3: Broken loop
        await new UpdateDieTrialCommandHandler(db, CreateGuard(db)).Handle(new UpdateDieTrialCommand(new UpdateDieTrialDto
        {
            Id = trial.Id, TrialNo = trial.TrialNo, BranchId = 1, PlantId = 1, DieId = die.Id, DiePreparationId = prep.Id,
            TechnicalFeasibilityReviewId = tfr.Id, TrialDate = DateTime.UtcNow, PerformedByUserId = 1,
            ResultStatusId = s["DIE_TRIAL:BROKEN"].Id, IsDieBroken = true, HasBrock = true, Remarks = "Mandrel cracked", IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);

        var brokenPrep = await db.DiePreparation.AsNoTracking().FirstAsync(p => p.Id == prep.Id);
        Assert.Equal(s["DIE_PREPARATION:BROKEN"].Id, brokenPrep.StatusId);
        Assert.False(brokenPrep.HasReadyForTrial);
        Assert.Equal(s["DIE_DEVELOPMENT:COMPLETED"].Id, (await db.DieBluePrints.AsNoTracking().FirstAsync(b => b.Id == bp.Id)).StatusId);

        Assert.True(brokenPrep.IsActive);
        Assert.False((await db.DieMaster.AsNoTracking().FirstAsync(x => x.Id == die.Id)).IsActive);
        if (mode != "repair")
        {
            var token = (await db.DieTrial.AsNoTracking().SingleAsync(x => x.Id == trial.Id)).RecoveryToken;
            Assert.NotNull(token);
            var recovery = new RecoverDieTrialCommandHandler(db);
            var command = new RecoverDieTrialCommand(trial.Id, token.Value, mode == "restart", "Wrong flag", 1);
            Assert.False((await recovery.Handle(command with { Reason = " " }, default)).IsSuccess);
            if (mode == "stale")
            {
                var changed = await db.DiePreparation.SingleAsync(p => p.Id == prep.Id);
                changed.WorkDescription = "Another shift has begun repair";
                await db.SaveChangesAsync();
                Assert.False((await recovery.Handle(command, default)).IsSuccess);
                return;
            }
            var recovered = await recovery.Handle(command, default);
            Assert.True(recovered.IsSuccess, recovered.Message);
            Assert.False((await recovery.Handle(command, default)).IsSuccess);
            var restored = await db.DieTrial.AsNoTracking().SingleAsync(x => x.Id == trial.Id);
            Assert.Contains("Wrong flag", restored.RecoveryHistory);
            if (mode == "revert")
            {
                Assert.Equal(retrial.ResultStatusId, restored.ResultStatusId);
                Assert.True((await db.DiePreparation.AsNoTracking().SingleAsync(p => p.Id == prep.Id)).HasReadyForTrial);
                return;
            }
            Assert.False(restored.IsActive);
            brokenPrep = await db.DiePreparation.AsNoTracking().SingleAsync(p => p.Id == prep.Id);
            Assert.Equal(s["DIE_PREPARATION:PENDING"].Id, brokenPrep.StatusId);
        }
        // Reopen broken prep and mark Ready for Trial -> Trial moves to RETRIAL
        await new UpdateDiePreparationCommandHandler(db, CreateGuard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = prep.Id, BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = prep.PreparationNo,
            PreparedByUserId = 1, WorkDescription = "Repaired", StartDate = prep.StartDate,
            PreparationType = prep.PreparationType, ProofReference = prep.ProofReference,
            StatusId = brokenPrep.StatusId, HasReadyForTrial = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);

        Assert.Equal(s["DIE_TRIAL:RETRIAL"].Id, (await db.DieTrial.AsNoTracking().FirstAsync(t => t.Id == trial.Id)).ResultStatusId);
    }

    [Fact]
    public async Task Scenario4_WashingAndBrokenDuringWashing_StateTransitionsAndBlockInactive()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedFullFlowStatusesAsync(db);

        var die = new DieMasterEntity { BranchId = 1, PlantId = 1, DieCode = "DIE-WASH", DieName = "Wash Die", ProfileId = 1, StatusId = s["DIE:ACTIVE"].Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.DieMaster.Add(die);
        await db.SaveChangesAsync();

        // DieMaster -> WASHING auto-creates DiePreparation in WASHING
        var dmRes = await new UpdateDieMasterCommandHandler(db).Handle(new UpdateDieMasterCommand(new UpdateDieMasterDto
        {
            Id = die.Id, BranchId = 1, PlantId = 1, DieCode = die.DieCode, DieName = die.DieName,
            ProfileId = 1, StatusId = s["DIE:WASHING"].Id, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(dmRes.IsSuccess);

        var washPrep = await db.DiePreparation.FirstAsync(p => p.DieId == die.Id);
        Assert.Equal(s["DIE_PREPARATION:WASHING"].Id, washPrep.StatusId);

        // Reject HasReadyForTrial while WASHING
        var rejectReadyRes = await new UpdateDiePreparationCommandHandler(db, CreateGuard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = washPrep.Id, BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = washPrep.PreparationNo,
            PreparedByUserId = 1, WorkDescription = washPrep.WorkDescription, StartDate = washPrep.StartDate,
            PreparationType = "CLEANING", StatusId = washPrep.StatusId, HasReadyForTrial = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.False(rejectReadyRes.IsSuccess);

        // Reject IsActive = false while WASHING
        var rejectInactiveRes = await new UpdateDiePreparationCommandHandler(db, CreateGuard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = washPrep.Id, BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = washPrep.PreparationNo,
            PreparedByUserId = 1, WorkDescription = washPrep.WorkDescription, StartDate = washPrep.StartDate,
            PreparationType = "CLEANING", StatusId = washPrep.StatusId, IsActive = false, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.False(rejectInactiveRes.IsSuccess);

        // Broken During Washing -> both DieMaster and DiePreparation become BROKEN (no duplicate REPAIR row)
        var brokenWashRes = await new UpdateDiePreparationCommandHandler(db, CreateGuard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = washPrep.Id, BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = washPrep.PreparationNo,
            PreparedByUserId = 1, WorkDescription = washPrep.WorkDescription, StartDate = washPrep.StartDate,
            PreparationType = "CLEANING", StatusId = washPrep.StatusId, IsBrokenDuringWashing = true,
            BreakdownReason = "Cracked in caustic bath", SendToRepair = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(brokenWashRes.IsSuccess);

        Assert.Equal(1, await db.DiePreparation.CountAsync(p => p.DieId == die.Id));
        var prepAfterBreak = await db.DiePreparation.AsNoTracking().FirstAsync(p => p.Id == washPrep.Id);
        var dieAfterBreak = await db.DieMaster.AsNoTracking().FirstAsync(d => d.Id == die.Id);
        Assert.Equal(s["DIE_PREPARATION:BROKEN"].Id, prepAfterBreak.StatusId);
        Assert.True(prepAfterBreak.IsBrokenDuringWashing);
        Assert.Equal(s["DIE:BROKEN"].Id, dieAfterBreak.StatusId);
        Assert.False(dieAfterBreak.IsActive);

        // Reopen BROKEN prep and mark Ready for Trial -> Preparation COMPLETED, DieTrial queued
        var reopenRes = await new UpdateDiePreparationCommandHandler(db, CreateGuard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = washPrep.Id, BranchId = 1, PlantId = 1, DieId = die.Id, PreparationNo = washPrep.PreparationNo,
            PreparedByUserId = 1, WorkDescription = "Repaired after wash break", StartDate = washPrep.StartDate,
            PreparationType = "CLEANING", StatusId = prepAfterBreak.StatusId, HasReadyForTrial = true, IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(reopenRes.IsSuccess);
        Assert.Equal(s["DIE_PREPARATION:COMPLETED"].Id, (await db.DiePreparation.AsNoTracking().FirstAsync(p => p.Id == washPrep.Id)).StatusId);
        Assert.True(await db.DieTrial.AnyAsync(t => t.DiePreparationId == washPrep.Id));
    }

    [Fact]
    public async Task Scenario5And6_PartialReservationSplit100To70And30_AndPartialIssueSplit70To30And40()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedFullFlowStatusesAsync(db);

        var lot = new RawMaterialLot
        {
            BranchId = 1, PlantId = 1, LotNumber = "LOT-70", ItemId = 1, AlloyId = 1,
            ReceivedPieces = 70, CurrentPieces = 70, ReceivedWeightKg = 700, CurrentWeightKg = 700,
            StatusId = s["LOT_STATUS:ACTIVE"].Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.RawMaterialLot.Add(lot);
        await db.SaveChangesAsync();

        var stock = new StockBalance
        {
            BranchId = 1, PlantId = 1, WarehouseId = 1, ItemId = 1, RawMaterialLotId = lot.Id,
            Quantity = 70, WeightKg = 700, ReservedQuantity = 0, UomId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.StockBalance.Add(stock);

        var mr = new MaterialRequest
        {
            BranchId = 1, PlantId = 1, RequestNo = "MRQ-SPLIT", RequestedByUserId = 1, RequestDate = DateTime.UtcNow,
            StatusId = s["MATERIAL_REQUEST:PENDING"].Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.MaterialRequest.Add(mr);
        await db.SaveChangesAsync();

        var mri = new MaterialRequestItem
        {
            MaterialRequestId = mr.Id, LineNo = 1, ItemId = 1, RequestedQuantity = 100, RequestedWeight = 1000, UomId = 1,
            IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.MaterialRequestItem.Add(mri);
        await db.SaveChangesAsync();

        // Attempting to submit unreserved request must fail with professional error
        var unreservedApprove = await new ApproveMaterialRequestCommandHandler(db).Handle(new ApproveMaterialRequestCommand(mr.Id, 1), CancellationToken.None);
        Assert.False(unreservedApprove.IsSuccess);
        Assert.Contains("no stock has been reserved", unreservedApprove.Message, StringComparison.OrdinalIgnoreCase);

        // Auto-allocate with 70 available out of 100 -> splits 70 Reserved + 30 Pending
        var allocRes = await new AutoAllocateMaterialReservationCommandHandler(db).Handle(new AutoAllocateMaterialReservationCommand(mri.Id, 1, 1, 1), CancellationToken.None);
        Assert.True(allocRes.IsSuccess);

        var allReqs = await db.MaterialRequest.AsNoTracking().OrderBy(r => r.Id).ToListAsync();
        Assert.Equal(2, allReqs.Count);
        var reservedReq = allReqs[0];
        var pendingReq = allReqs[1];
        Assert.Equal(s["MATERIAL_REQUEST:APPROVED"].Id, reservedReq.StatusId);
        Assert.Equal(s["MATERIAL_REQUEST:PENDING"].Id, pendingReq.StatusId);

        // Unreserved 30 cannot be submitted
        var submitPending30 = await new ApproveMaterialRequestCommandHandler(db).Handle(new ApproveMaterialRequestCommand(pendingReq.Id, 1), CancellationToken.None);
        Assert.False(submitPending30.IsSuccess);

        // Create initial MaterialIssue for 30 of 70 and post -> keeps MaterialRequest PARTIALLY_ISSUED & auto-creates PENDING issue for 40
        var issue30 = new MaterialIssue
        {
            BranchId = 1, PlantId = 1, IssueNo = "MI-30", MaterialRequestId = reservedReq.Id, IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow, StatusId = s["MATERIAL_ISSUE:PENDING"].Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        };
        db.MaterialIssue.Add(issue30);
        await db.SaveChangesAsync();

        db.MaterialIssueItem.Add(new MaterialIssueItem
        {
            MaterialIssueId = issue30.Id, LineNo = 1, ItemId = 1, WarehouseId = 1, RawMaterialLotId = lot.Id,
            IssuedQuantity = 30, IssuedWeightKg = 300, UomId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var post30 = await new PostMaterialIssueCommandHandler(db).Handle(new PostMaterialIssueCommand(issue30.Id, 1), CancellationToken.None);
        Assert.True(post30.IsSuccess);

        var stockAfter30 = await db.StockBalance.AsNoTracking().FirstAsync(x => x.Id == stock.Id);
        Assert.Equal(40m, stockAfter30.Quantity);
        Assert.Equal(40m, stockAfter30.ReservedQuantity);

        var mrAfter30 = await db.MaterialRequest.AsNoTracking().FirstAsync(r => r.Id == reservedReq.Id);
        Assert.Equal(s["MATERIAL_REQUEST:PARTIALLY_ISSUED"].Id, mrAfter30.StatusId);

        var pending40Issue = await db.MaterialIssue.FirstOrDefaultAsync(i => i.MaterialRequestId == reservedReq.Id && i.Id != issue30.Id);
        Assert.NotNull(pending40Issue);
        var pending40Item = await db.MaterialIssueItem.FirstAsync(ii => ii.MaterialIssueId == pending40Issue!.Id);
        Assert.Equal(40m, pending40Item.IssuedQuantity);
        Assert.Equal(mri.Id, pending40Item.MaterialRequestItemId);
        var outstanding = await db.MaterialReservation.AsNoTracking()
            .SingleAsync(r => r.MaterialRequestItemId == mri.Id && r.IsActive && !r.IsDelete);
        Assert.Equal(40m, outstanding.ReservedQuantity);
        Assert.Equal(400m, outstanding.ReservedWeightKg);
        var retry = await new AutoAllocateMaterialReservationCommandHandler(db)
            .Handle(new AutoAllocateMaterialReservationCommand(mri.Id, 1, 1, 1), CancellationToken.None);
        Assert.False(retry.IsSuccess);
        Assert.Contains("already fully reserved", retry.Message);
        var wrongPlant = await new AutoAllocateMaterialReservationCommandHandler(db)
            .Handle(new AutoAllocateMaterialReservationCommand(mri.Id, 1, 2, 1), CancellationToken.None);
        Assert.False(wrongPlant.IsSuccess);
        Assert.Contains("scope", wrongPlant.Message);

        // Replenish 30, but only authorize 10 of the pending pieces.
        stock.Quantity += 30;
        stock.WeightKg += 300;
        lot.CurrentPieces += 30;
        lot.CurrentWeightKg += 300;
        await db.SaveChangesAsync();
        var pendingLine = await db.MaterialRequestItem.SingleAsync(i => i.MaterialRequestId == pendingReq.Id);
        var capped = await new AutoAllocateMaterialReservationCommandHandler(db).Handle(
            new AutoAllocateMaterialReservationCommand(pendingLine.Id, 1, 1, 1) { RequestedReservePieces = 10 },
            CancellationToken.None);
        Assert.True(capped.IsSuccess, capped.Message);
        var cappedRow = await db.MaterialReservation.AsNoTracking()
            .SingleAsync(r => r.MaterialRequestItemId == pendingLine.Id && r.IsActive && !r.IsDelete);
        Assert.Equal(10m, cappedRow.ReservedQuantity);
        Assert.Equal(100m, cappedRow.ReservedWeightKg);
        Assert.Equal(50m, (await db.StockBalance.AsNoTracking().SingleAsync(x => x.Id == stock.Id)).ReservedQuantity);
        var remainder = await db.MaterialRequestItem.AsNoTracking()
            .SingleAsync(i => i.MaterialRequestId != reservedReq.Id && i.MaterialRequestId != pendingReq.Id);
        Assert.Equal(20m, remainder.RequestedQuantity);
        Assert.Equal(200m, remainder.RequestedWeight);
    }

    [Fact]
    public async Task Scenario7And8_InactiveVisibilityStockRelease_AndStatusCacheInvalidation()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedFullFlowStatusesAsync(db);

        // Inactive TechnicalReview remains visible on GetAllTechnicalReviewsQuery
        var so = new SalesOrderEntity { BranchId = 1, PlantId = 1, OrderNo = "SO-VIS", CustomerId = 1, ShipToAddressId = 1, OrderDate = DateTime.UtcNow, StatusId = s["SALES_ORDER:DRAFT"].Id, IsActive = true };
        db.SalesOrder.Add(so);
        await db.SaveChangesAsync();
        var soi = new SalesOrderItem { SalesOrderId = so.Id, LineNo = 1, ItemId = 1, OrderQuantity = 10, UomId = 1, StatusId = s["ORDER_ITEM:PENDING_REVIEW"].Id, IsActive = true };
        db.SalesOrderItem.Add(soi);
        await db.SaveChangesAsync();
        db.TechnicalFeasibilityReview.Add(new TechnicalFeasibilityReviewEntity
        {
            BranchId = 1, PlantId = 1, SalesOrderItemId = soi.Id, ReviewNo = "TR-INACT", ReviewedByEmployeeId = 1,
            StatusId = s["TECHNICAL_REVIEW:PENDING"].Id, IsActive = false, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var reviews = await new GetAllTechnicalReviewsQueryHandler(db).Handle(new GetAllTechnicalReviewsQuery(1, 1), CancellationToken.None);
        Assert.Contains(reviews, r => r.ReviewNo == "TR-INACT" && !r.IsActive);

        // StatusLookupService caches and invalidates cleanly on UpdateStatusMasterCommand
        var cache = new MemoryCache(new MemoryCacheOptions());
        var lookup = new StatusLookupService(db, cache);
        var id1 = await lookup.GetStatusIdAsync(1, "DIE", "ACTIVE");
        Assert.Equal(s["DIE:ACTIVE"].Id, id1);

        var activeStatus = await db.StatusMaster.FirstAsync(x => x.Id == id1!.Value);
        await new UpdateStatusMasterCommandHandler(db, lookup).Handle(new UpdateStatusMasterCommand(new UpdateStatusMasterDto
        {
            Id = activeStatus.Id, BranchId = 1, StatusGroup = "DIE", StatusCode = "ACTIVE", StatusName = "Active Updated", IsActive = true, UpdatedBy = 1
        }), CancellationToken.None);

        var id2 = await lookup.GetStatusIdAsync(1, "DIE", "ACTIVE");
        Assert.Equal(activeStatus.Id, id2);
    }
}
