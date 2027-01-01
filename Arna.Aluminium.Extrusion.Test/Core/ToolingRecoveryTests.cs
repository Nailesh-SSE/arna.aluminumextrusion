using Arna.Aluminium.Extrusion.Application.Common.Behaviors;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using Arna.Aluminium.Extrusion.Domain.Enums;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;
using E = Arna.Aluminium.Extrusion.Domain.Entities.Core;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class ToolingRecoveryTests
{
    [Theory]
    [InlineData("DieBluePrints", false)]
    [InlineData("DieBluePrints", true)]
    [InlineData("DiePreparation", false)]
    [InlineData("DiePreparation", true)]
    [InlineData("TechnicalFeasibilityReview", false)]
    [InlineData("TechnicalFeasibilityReview", true)]
    public async Task RecoverOnceAndRejectStaleOrUnauthorizedOperations(string stage, bool restart)
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var actor = await db.Users.FirstAsync(u => u.IsGlobal);
        var die = new E.DieMaster { BranchId = 1, PlantId = 1, IsActive = false };
        var item = new E.SalesOrderItem { SalesOrderId = 1 };
        db.AddRange(die, item);
        foreach (var group in new[] { "DIE_DEVELOPMENT", "DIE_PREPARATION", "TECHNICAL_REVIEW", "ORDER_ITEM", "DIE" })
            db.StatusMaster.Add(new E.StatusMaster { StatusGroup = group, BranchId = 1, StatusName = group,
                StatusCode = group switch { "DIE" => "TRIAL", "ORDER_ITEM" => "PENDING_REVIEW", _ => "PENDING" } });
        await db.SaveChangesAsync();
        BaseEntity root = stage switch
        {
            "DieBluePrints" => new E.DieBluePrints { BranchId = 1, PlantId = 1, DieId = die.Id, StatusId = 777 },
            "DiePreparation" => new E.DiePreparation { BranchId = 1, PlantId = 1, DieId = die.Id, StatusId = 777 },
            _ => new E.TechnicalFeasibilityReview { BranchId = 1, PlantId = 1, SalesOrderItemId = item.Id, StatusId = 777 }
        };
        db.Add(root);
        await db.SaveChangesAsync();
        async Task<Result> Change()
        {
            db.Entry(root).Property<int>("StatusId").CurrentValue = 888;
            if (root is E.DieBluePrints)
                db.DiePreparation.Add(new E.DiePreparation { BranchId = 1, PlantId = 1, DieId = die.Id });
            if (root is E.DiePreparation)
                db.DieTrial.Add(new E.DieTrial { BranchId = 1, PlantId = 1, DieId = die.Id, DiePreparationId = root.Id });
            await db.SaveChangesAsync();
            return Result.Success();
        }
        var saved = stage switch
        {
            "DieBluePrints" => await new ToolingBehavior<UpdateDieBluePrintsCommand, Result>(db).Handle(new(), Change, default),
            "DiePreparation" => await new ToolingBehavior<UpdateDiePreparationCommand, Result>(db).Handle(new(), Change, default),
            _ => await new ToolingBehavior<UpdateTechnicalFeasibilityReviewCommand, Result>(db).Handle(new(), Change, default)
        };
        Assert.True(saved.IsSuccess);
        db.ChangeTracker.Clear();
        var service = new ToolingRecovery(db);
        var (row, decision) = await service.Load(stage, root.Id, actor.Id, 1, default);
        Assert.NotNull(decision);
        var stamp = ToolingRecovery.Stamp(row!, decision);
        Task<Result> Apply(int user, string version) => service.Apply(stage, root.Id, version, restart, "Worker correction", user, 1, default);
        Assert.False((await Apply(-1, stamp)).IsSuccess);
        Assert.False((await Apply(actor.Id, "stale")).IsSuccess);
        var recovered = await Apply(actor.Id, stamp);
        Assert.True(recovered.IsSuccess, recovered.Message);
        Assert.False((await Apply(actor.Id, stamp)).IsSuccess);
        Assert.Equal(restart ? "Restart" : "Revert", decision.Action);
        var restored = db.Entry(row!).Property<int>("StatusId").CurrentValue;
        if (restart) Assert.Equal("PENDING", db.StatusMaster.Single(s => s.Id == restored).StatusCode);
        else Assert.Equal(777, restored);
        Assert.Empty(db.DieTrial.Where(t => !t.IsDelete));
        if (stage == "DieBluePrints") Assert.Empty(db.DiePreparation.Where(p => !p.IsDelete));
    }

    [Fact]
    public async Task PlantWorkerNeedsMatchingRoleAndEditGrant()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var worker = await db.Users.FirstAsync();
        worker.IsGlobal = false;
        var branch = await db.Branch.FirstAsync();
        branch.CompanyId = 1;
        var role = new Role { RoleName = "Tooling tester", CompanyId = 1 };
        var form = new Forms { FormCode = "DIETRIAL" };
        db.AddRange(role, form);
        var rule = new FormBusinessRules { FormId = form.Id, RulesCode = "EDIT" };
        db.Add(rule);
        var grant = new FormRulesPermission { FormId = form.Id, FormRulesId = rule.Id, RoleId = role.Id };
        db.AddRange(grant, new UsersInRole { RoleId = role.Id, UserId = worker.Id, BranchId = branch.Id,
            CompanyId = 1, AccessScope = AccessScope.Plant, PlantIds = "[1]" });
        await db.SaveChangesAsync();
        var recovery = new ToolingRecovery(db);
        Task<bool> Allowed(int r, int plant) => recovery.CanRecoverAsync(worker.Id, r, "DieTrial", branch.Id, plant, default);
        Assert.True(await Allowed(role.Id, 1));
        Assert.False(await Allowed(role.Id, 2));
        Assert.False(await Allowed(-1, 1));
        grant.IsAllowRules = false;
        await db.SaveChangesAsync();
        Assert.False(await Allowed(role.Id, 1));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HistoricalTrial_HasNoInventedUndo_AndCannotRestartAfterProduction(bool started)
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var actor = await db.Users.FirstAsync(u => u.IsGlobal);
        var broken = new E.StatusMaster { StatusGroup = "DIE_TRIAL", StatusCode = "BROKEN", StatusName = "Broken" };
        db.Add(broken);
        foreach (var (group,code) in new[] { ("DIE_PREPARATION","PENDING"), ("DIE_TRIAL","PENDING"), ("DIE","TRIAL") })
            db.Add(new E.StatusMaster { StatusGroup = group, StatusCode = code, StatusName = code });
        var die = new E.DieMaster { BranchId = 1, PlantId = 1, IsActive = false };
        db.Add(die);
        var prep = new E.DiePreparation { BranchId = 1, PlantId = 1, DieId = die.Id };
        db.Add(prep);
        await db.SaveChangesAsync();
        var trial = new E.DieTrial { BranchId = 1, PlantId = 1, DieId = die.Id, DiePreparationId = prep.Id,
            ResultStatusId = broken.Id, IsDieBroken = true, Remarks = "Historical" };
        db.Add(trial);
        if (started) db.Add(new E.ProductionOrderItem { DieId = die.Id, SalesOrderItemId = 99 });
        await db.SaveChangesAsync();
        var service = new ToolingRecovery(db);
        var stamp = ToolingRecovery.Stamp(trial, null);
        Task<Result> Apply(bool restart) => service.Apply("DieTrial", trial.Id, stamp, restart, "Wrong historical flag", actor.Id, 1, default);
        Assert.False((await Apply(false)).IsSuccess);
        var result = await Apply(true);
        Assert.Equal(!started, result.IsSuccess);
        Assert.False(die.IsActive);
        Assert.Equal(started, trial.IsDieBroken);
        if (!started) Assert.Contains("Historical", db.Set<E.DieWorkflowDecision>().Single().Changes);
    }

    [Fact]
    public async Task BlueprintDelete_AndGuard_BlockWhenLinkedPreparationMatchesProofReference()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var bpPending = new E.StatusMaster { BranchId = 1, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "PENDING", StatusName = "Pending" };
        var prepPending = new E.StatusMaster { BranchId = 1, StatusGroup = "DIE_PREPARATION", StatusCode = "PENDING", StatusName = "Pending" };
        db.AddRange(bpPending, prepPending);
        await db.SaveChangesAsync();

        var bp = new E.DieBluePrints { BranchId = 1, PlantId = 1, DevelopmentNo = "DEV-REF-001", StatusId = bpPending.Id, DieId = null };
        db.Add(bp);
        await db.SaveChangesAsync();

        db.Add(new E.DiePreparation { BranchId = 1, PlantId = 1, DieId = 0, PreparationNo = "PREP-REF-001", ProofReference = "DEV-REF-001", StatusId = prepPending.Id });
        await db.SaveChangesAsync();

        var guard = new WorkflowGuardService(db, null!);
        var cap = await guard.GetDieBluePrintsCapabilityAsync(bp.Id);
        Assert.False(cap.CanDelete);

        var withoutGuard = await new DeleteDieBluePrintsCommandHandler(db).Handle(new DeleteDieBluePrintsCommand(bp.Id), default);
        Assert.False(withoutGuard.IsSuccess);
        Assert.False(bp.IsDelete);
    }

    [Theory]
    [InlineData("PASS")]
    [InlineData("TR_PASS")]
    [InlineData("APPROVED")]
    public async Task ApprovedTechnicalReview_IsLockedWithoutBlueprintOrPo_AndCannotBeDeleted(string code)
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var status = new E.StatusMaster { BranchId = 1, StatusGroup = "TECHNICAL_REVIEW", StatusCode = code, StatusName = code };
        db.Add(status);
        await db.SaveChangesAsync();

        var item = new E.SalesOrderItem { SalesOrderId = 1 };
        db.Add(item);
        await db.SaveChangesAsync();

        var review = new E.TechnicalFeasibilityReview { BranchId = 1, PlantId = 1, SalesOrderItemId = item.Id, ReviewNo = $"TR-{code}", StatusId = status.Id };
        db.Add(review);
        await db.SaveChangesAsync();

        var guard = new WorkflowGuardService(db, null!);
        var cap = await guard.GetTechnicalReviewCapabilityAsync(review.Id);
        Assert.False(cap.CanEdit);
        Assert.False(cap.CanToggleActive);
        Assert.False(cap.CanDelete);

        var deleteRes = await new DeleteTechnicalFeasibilityReviewCommandHandler(db).Handle(new DeleteTechnicalFeasibilityReviewCommand(review.Id), default);
        Assert.False(deleteRes.IsSuccess);
        Assert.False(review.IsDelete);
    }

    [Fact]
    public async Task DeleteTechnicalReview_AndSalesOrder_BlockOrCleanPendingBlueprintProperly()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var soDraft = new E.StatusMaster { BranchId = 1, StatusGroup = "SALES_ORDER", StatusCode = "DRAFT", StatusName = "Draft" };
        var trPending = new E.StatusMaster { BranchId = 1, StatusGroup = "TECHNICAL_REVIEW", StatusCode = "PENDING", StatusName = "Pending" };
        var bpPending = new E.StatusMaster { BranchId = 1, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "PENDING", StatusName = "Pending" };
        var prepPending = new E.StatusMaster { BranchId = 1, StatusGroup = "DIE_PREPARATION", StatusCode = "PENDING", StatusName = "Pending" };
        db.AddRange(soDraft, trPending, bpPending, prepPending);
        await db.SaveChangesAsync();

        // Case 1: Linked blueprint already has a preparation via ProofReference -> both TR and SO delete blocked
        var so1 = new E.SalesOrder { BranchId = 1, PlantId = 1, OrderNo = "SO-BLOCK", StatusId = soDraft.Id };
        db.Add(so1);
        await db.SaveChangesAsync();
        var item1 = new E.SalesOrderItem { SalesOrderId = so1.Id };
        db.Add(item1);
        await db.SaveChangesAsync();
        var tr1 = new E.TechnicalFeasibilityReview { BranchId = 1, PlantId = 1, SalesOrderItemId = item1.Id, ReviewNo = "TR-BLOCK", StatusId = trPending.Id };
        db.Add(tr1);
        await db.SaveChangesAsync();
        var bp1 = new E.DieBluePrints { BranchId = 1, PlantId = 1, TechnicalFeasibilityReviewId = tr1.Id, DevelopmentNo = "DEV-BLOCK", StatusId = bpPending.Id };
        db.Add(bp1);
        db.Add(new E.DiePreparation { BranchId = 1, PlantId = 1, DieId = 0, PreparationNo = "PREP-BLOCK", ProofReference = "DEV-BLOCK", StatusId = prepPending.Id });
        await db.SaveChangesAsync();

        Assert.False((await new DeleteTechnicalFeasibilityReviewCommandHandler(db).Handle(new DeleteTechnicalFeasibilityReviewCommand(tr1.Id), default)).IsSuccess);
        Assert.False((await new Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands.DeleteSalesOrderCommandHandler(db).Handle(
            new Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands.DeleteSalesOrderCommand(so1.Id, 1), default)).IsSuccess);

        // Case 2: Clean draft SO with pending review & pending blueprint (no prep) -> cascades soft-delete to blueprint too
        var so2 = new E.SalesOrder { BranchId = 1, PlantId = 1, OrderNo = "SO-CLEAN", StatusId = soDraft.Id };
        db.Add(so2);
        await db.SaveChangesAsync();
        var item2 = new E.SalesOrderItem { SalesOrderId = so2.Id };
        db.Add(item2);
        await db.SaveChangesAsync();
        var tr2 = new E.TechnicalFeasibilityReview { BranchId = 1, PlantId = 1, SalesOrderItemId = item2.Id, ReviewNo = "TR-CLEAN", StatusId = trPending.Id };
        db.Add(tr2);
        await db.SaveChangesAsync();
        var bp2 = new E.DieBluePrints { BranchId = 1, PlantId = 1, TechnicalFeasibilityReviewId = tr2.Id, DevelopmentNo = "DEV-CLEAN", StatusId = bpPending.Id };
        db.Add(bp2);
        await db.SaveChangesAsync();

        var delSo2 = await new Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands.DeleteSalesOrderCommandHandler(db).Handle(
            new Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands.DeleteSalesOrderCommand(so2.Id, 1), default);
        Assert.True(delSo2.IsSuccess, delSo2.Message);
        Assert.True(so2.IsDelete);
        Assert.True(tr2.IsDelete);
        Assert.True(bp2.IsDelete);
    }
}
