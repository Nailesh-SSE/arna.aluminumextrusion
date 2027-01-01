using Arna.Aluminium.Extrusion.Application.Common.Behaviors;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Domain.Enums;
using Arna.Aluminium.Extrusion.Share.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Application.Common.Workflows;

public sealed class ToolingRecovery(IApplicationDbContext context)
{
    private readonly DbContext db = (DbContext)context;
    private static readonly Dictionary<string,Type> Types = new[] { typeof(TechnicalFeasibilityReview), typeof(DieBluePrints),
        typeof(DiePreparation), typeof(DieTrial), typeof(DieMaster), typeof(ProfileMaster), typeof(SalesOrderItem),
        typeof(SalesOrder), typeof(ProductionOrder), typeof(ProductionOrderItem) }.ToDictionary(t => t.Name);

    public async Task<bool> CanRecoverAsync(int userId, int roleId, string stage, int branch, int plant, CancellationToken ct)
    {
        var code = stage switch
        {
            nameof(TechnicalFeasibilityReview) => "TECHREVIEW", nameof(DieBluePrints) => "DIEBLUEPRINTS",
            nameof(DiePreparation) => "DIEPREPARATION", nameof(DieTrial) => "DIETRIAL", _ => null
        };
        if (code == null || userId <= 0) return false;
        var user = await context.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == userId && !u.IsDelete && u.IsActive, ct);
        if (user == null || !user.IsLoginAllowed) return false;
        if (user.IsGlobal) return true;
        var company = await context.Branch.Where(b => b.Id == branch && !b.IsDelete && b.IsActive).Select(b => b.CompanyId).SingleOrDefaultAsync(ct);
        if (!company.HasValue || (user.CompanyId.HasValue && user.CompanyId != company)) return false;
        var memberships = await (from m in context.UsersInRole
            join r in context.Role on m.RoleId equals r.Id
            join p in context.FormRulesPermission on r.Id equals p.RoleId
            join f in context.Forms on p.FormId equals f.Id
            join rule in context.FormBusinessRules on p.FormRulesId equals rule.Id
            where m.UserId == userId && m.RoleId == roleId && m.IsActive && !m.IsDelete && r.IsActive && !r.IsDelete &&
                (r.CompanyId == null || r.CompanyId == company) && (r.BranchId == null || r.BranchId == branch) &&
                (r.PlantId == null || r.PlantId == plant) && (m.CompanyId == null || m.CompanyId == company) &&
                p.IsAllowRules && p.IsActive && !p.IsDelete && f.FormCode == code && f.IsActive && !f.IsDelete &&
                rule.FormId == f.Id && rule.RulesCode == "EDIT" && rule.IsActive && !rule.IsDelete
            select m).AsNoTracking().ToListAsync(ct);
        foreach (var m in memberships)
        {
            if (m.AccessScope == AccessScope.Company && m.CompanyId == company) return true;
            if (m.BranchId != branch) continue;
            if (m.AccessScope == AccessScope.Branch) return true;
            if (m.AccessScope == AccessScope.Plant)
                try { if (JsonSerializer.Deserialize<int[]>(m.PlantIds ?? "[]")?.Contains(plant) == true) return true; }
                catch (JsonException) { continue; }
        }
        return false;
    }

    public async Task<(BaseEntity? Row, DieWorkflowDecision? Decision)> Load(string stage, int id, int actor, int role, CancellationToken ct)
    {
        if (stage is not (nameof(TechnicalFeasibilityReview) or nameof(DieBluePrints) or nameof(DiePreparation) or nameof(DieTrial)))
            return default;
        if (await db.FindAsync(Types[stage], new object[] { id }, ct) is not BaseEntity row || row.IsDelete) return default;
        var branch = db.Entry(row).Property<int>("BranchId").CurrentValue;
        var plant = db.Entry(row).Property<int>("PlantId").CurrentValue;
        if (!await CanRecoverAsync(actor, role, stage, branch, plant, ct)) return default;
        return (row, await db.Set<DieWorkflowDecision>().Where(x => x.Stage == stage && x.RecordId == id)
            .OrderByDescending(x => x.Id).FirstOrDefaultAsync(ct));
    }

    public static string Stamp(BaseEntity row, DieWorkflowDecision? decision) =>
        $"{decision?.Id ?? 0}-{row.UpdatedOn?.Ticks ?? 0}-{decision?.RecoveredUtc?.Ticks ?? 0}";

    public Task<Result> Apply(string stage, int id, string stamp, bool restart, string reason, int actor, int role, CancellationToken ct) =>
        context.ExecuteInTransactionAsync(async token =>
        {
            if (context is IToolingLock gate) await gate.LockToolingAsync(token);
            var (row, decision) = await Load(stage, id, actor, role, token);
            if (row == null || stamp != Stamp(row, decision) || decision?.RecoveredUtc != null)
                return Result.Failure("Access denied or decision changed. Refresh the list.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Length > 500) return Result.Failure("Enter a reason of 1–500 characters.");
            if (decision == null && (!restart || row is not DieTrial { RecoveryToken: null } historical || historical.RecoveryHistory != null))
                return Result.Failure("No saved prior state. Only eligible historical trials can restart.");
            var changes = decision == null ? Array.Empty<ToolingChange>() : JsonSerializer.Deserialize<ToolingChange[]>(decision.Changes)!;
            var source = changes.FirstOrDefault(x => x.Kind == stage && x.Id == id);
            if (!restart && source?.Before == null) return Result.Failure("No previous version. Choose Restart.");
            var restore = new List<(BaseEntity Row, ToolingChange Change)>();
            foreach (var change in changes)
            {
                if (!Types.TryGetValue(change.Kind, out var type) || await db.FindAsync(type, new object[] { change.Id }, token) is not BaseEntity linked ||
                    linked.IsDelete || linked is ProductionOrder or ProductionOrderItem)
                    return Result.Failure("Linked work has progressed or was removed.");
                var saved = JsonSerializer.Deserialize(change.After, type)!;
                // RequiredDate is a SQL date. EF retains the original time until the row is read back.
                if (saved is DieBluePrints blueprint) blueprint.RequiredDate = blueprint.RequiredDate?.Date;
                foreach (var field in db.Entry(linked).Properties)
                {
                    var prop = field.Metadata.PropertyInfo;
                    if (prop != null && !Equals(linked is DieBluePrints && prop.Name == nameof(DieBluePrints.RequiredDate) && field.CurrentValue is DateTime date ? date.Date : field.CurrentValue, prop.GetValue(saved)))
                        return Result.Failure($"The linked {change.Kind} changed after this decision.");
                }
                restore.Add((linked, change));
            }

            int? die = row switch { DiePreparation p => p.DieId, DieBluePrints b => b.DieId,
                DieTrial t => t.DieId, TechnicalFeasibilityReview r => r.RequiredDieId, _ => null };
            int? review = row switch { TechnicalFeasibilityReview r => r.Id, DieBluePrints b => b.TechnicalFeasibilityReviewId,
                DieTrial t => t.TechnicalFeasibilityReviewId, _ => null };
            var dies = restore.Select(x => x.Row).OfType<DieMaster>().Select(x => x.Id).Append(die ?? 0).Distinct().ToArray();
            var itemId = (row as TechnicalFeasibilityReview)?.SalesOrderItemId ?? 0;
            if (await context.ProductionOrderItem.AnyAsync(i => !i.IsDelete && (i.SalesOrderItemId == itemId ||
                (review != null && i.TechnicalFeasibilityReviewId == review) || (i.DieId != null && dies.Contains(i.DieId.Value))), token))
                return Result.Failure("A production order depends on this work.");
            var prepId = (row as DiePreparation)?.Id ?? (row as DieTrial)?.DiePreparationId ?? 0;
            var trials = await context.DieTrial.Where(t => !t.IsDelete && ((t.DieId != null && dies.Contains(t.DieId.Value)) ||
                (prepId > 0 && t.DiePreparationId == prepId) || (review != null && t.TechnicalFeasibilityReviewId == review)))
                .Select(t => t.Id).ToListAsync(token);
            if (trials.Any(n => row is DieTrial ? n > id : !restore.Any(x => x.Row is DieTrial && x.Row.Id == n)))
                return Result.Failure("A later trial prevents recovery.");
            if (row is TechnicalFeasibilityReview or DieBluePrints or DieTrial)
            {
                var preps = await context.DiePreparation.Where(p => !p.IsDelete && dies.Contains(p.DieId) && p.Id > prepId)
                    .Select(p => p.Id).ToListAsync(token);
                if (preps.Any(n => !restore.Any(x => x.Row is DiePreparation && x.Row.Id == n)))
                    return Result.Failure("Preparation has already progressed.");
            }
            if (row is TechnicalFeasibilityReview)
            {
                var blueprints = await context.DieBluePrints.Where(b => !b.IsDelete && b.TechnicalFeasibilityReviewId == id)
                    .Select(b => b.Id).ToListAsync(token);
                if (blueprints.Any(n => !restore.Any(x => x.Row is DieBluePrints && x.Row.Id == n)))
                    return Result.Failure("The review has linked tooling. Recover the tooling first.");
            }
            if (await context.TechnicalFeasibilityReview.AnyAsync(r => !r.IsDelete && r.Id != (review ?? 0) &&
                r.RequiredDieId != null && dies.Contains(r.RequiredDieId.Value) && r.IsActive, token))
                return Result.Failure("Another technical review uses this die.");
            foreach (var (created, _) in restore.Where(x => x.Change.Before == null))
            {
                if (created is DieMaster && await context.BOMDieAssignment.AnyAsync(a => !a.IsDelete && a.DieId == created.Id, token))
                    return Result.Failure("The generated die is already assigned to a BOM.");
                if (created is ProfileMaster && (await context.BillOfMaterial.AnyAsync(b => !b.IsDelete && b.ProfileId == created.Id, token) ||
                    await context.SalesOrderItem.AnyAsync(i => !i.IsDelete && i.Id != itemId && i.ProfileId == created.Id, token)))
                    return Result.Failure("Another order or BOM uses the generated profile.");
            }
            var branch = db.Entry(row).Property<int>("BranchId").CurrentValue;
            var statuses = await context.StatusMaster.Where(s => !s.IsDelete && s.IsActive &&
                (s.BranchId == branch || s.BranchId == null || s.BranchId == 1)).OrderByDescending(s => s.BranchId == branch).ToListAsync(token);
            int? Status(string group, params string[] codes) => statuses.FirstOrDefault(s => s.StatusGroup == group && codes.Contains(s.StatusCode))?.Id;
            var pending = Status(row switch { DieBluePrints => "DIE_DEVELOPMENT", DiePreparation => "DIE_PREPARATION",
                TechnicalFeasibilityReview => "TECHNICAL_REVIEW", _ => "DIE_TRIAL" }, "PENDING");
            var itemStatus = Status("ORDER_ITEM", "PENDING_REVIEW", "ITEM_PENDING_TECH_REVIEW");
            if (restart && (pending == null || (itemId > 0 && itemStatus == null)))
                return Result.Failure("Configure pending statuses before restarting.");
            var now = DateTime.UtcNow;
            void Touch(BaseEntity x) { x.UpdatedBy = actor; x.UpdatedOn = now; }
            if (restart && row is DiePreparation restarting)
            {
                var heldDie = await context.DieMaster.SingleOrDefaultAsync(d => d.Id == restarting.DieId && !d.IsDelete, token);
                var holdStatus = Status("DIE", "TRIAL");
                if (heldDie == null || holdStatus == null) return Result.Failure("The die cannot be held for preparation.");
            }
            if (row is DieTrial old)
            {
                var prep = await context.DiePreparation.SingleOrDefaultAsync(p => p.Id == prepId && p.DieId == die && !p.IsDelete, token);
                var master = await context.DieMaster.SingleOrDefaultAsync(d => d.Id == die && !d.IsDelete, token);
                var ready = Status("DIE_PREPARATION", "PENDING");
                var held = Status("DIE", "TRIAL");
                if (!statuses.Any(s => s.Id == old.ResultStatusId && s.StatusGroup == "DIE_TRIAL" &&
                    s.StatusCode is "FAIL" or "BROKEN" or "PASS" or "APPROVED" or "CORRECTION" or "RETEST_REQUIRED" or "CONDITIONAL"))
                    return Result.Failure("Only a completed historical decision can restart.");
                if (prep == null || master == null || ready == null || held == null || prep.BranchId != branch ||
                    master.BranchId != branch || prep.PlantId != old.PlantId || master.PlantId != old.PlantId ||
                    prep.UpdatedOn > old.UpdatedOn || master.UpdatedOn > old.UpdatedOn ||
                    await context.TechnicalFeasibilityReview.AnyAsync(r => r.Id == review && !r.IsDelete &&
                        context.StatusMaster.Any(s => s.Id == r.StatusId && (s.StatusCode == "TR_PASS" || s.StatusCode == "PASS" || s.StatusCode == "APPROVED")), token))
                    return Result.Failure("Historical tooling has changed or is approved. Restart blocked.");
                decision = new DieWorkflowDecision { Stage = stage, RecordId = id, SavedBy = actor, SavedUtc = now,
                    Changes = JsonSerializer.Serialize(new { old, prep, master }) };
                db.Add(decision);
                master.IsActive = false;
                master.StatusId = held.Value;
                prep.HasReadyForTrial = prep.IsBrokenDuringWashing = false;
                prep.IsActive = true;
                prep.StatusId = ready.Value;
                prep.BreakdownReason = null;
                old.HasPass = old.HasBrock = old.IsDieBroken = old.CorrectionRequired = old.DirectPreparationRequired = old.RemakeRequired = false;
                old.IsActive = false;
                old.ResultStatusId = pending!.Value;
                old.RecoveryHistory = JsonSerializer.Serialize(new { actor, now, reason, action = "Historical restart" });
                Touch(master); Touch(prep);
            }
            foreach (var (linked, change) in restore)
            {
                if (restart && linked == row) continue;
                if (change.Before != null)
                    db.Entry(linked).CurrentValues.SetValues(JsonSerializer.Deserialize(change.Before, linked.GetType())!);
                else
                {
                    linked.IsDelete = true;
                    linked.IsActive = false;
                }
                Touch(linked);
            }
            if (restart)
            {
                row.IsActive = true;
                switch (row)
                {
                    case DiePreparation p:
                        var heldDie = await context.DieMaster.SingleAsync(d => d.Id == p.DieId, token);
                        heldDie.IsActive = false;
                        heldDie.StatusId = Status("DIE", "TRIAL")!.Value;
                        Touch(heldDie);
                        p.StatusId = pending!.Value;
                        p.HasReadyForTrial = p.IsBrokenDuringWashing = false;
                        p.BreakdownReason = null;
                        p.EndDate = null;
                        break;
                    case DieBluePrints b:
                        b.StatusId = pending!.Value;
                        b.HasReadyForPreparation = false;
                        if (restore.Any(x => x.Row is DieMaster && x.Row.IsDelete)) b.DieId = null;
                        break;
                    case TechnicalFeasibilityReview r:
                        r.StatusId = pending!.Value;
                        r.RequiredDieId = r.RequiredBOMId = null;
                        r.NewCustomDieRequired = r.NewCustomProfileRequired = false;
                        var item = await context.SalesOrderItem.SingleAsync(i => i.Id == itemId, token);
                        item.StatusId = itemStatus!.Value;
                        Touch(item);
                        break;
                    case DieTrial t: t.IsActive = false; break;
                }
            }
            Touch(row);
            decision!.RecoveredUtc = now;
            decision.RecoveredBy = actor;
            decision.Reason = reason.Trim();
            decision.Action = restart ? "Restart" : "Revert";
            await db.SaveChangesAsync(token);
            return Result.Success(restart ? "Restarted. Review pending work before continuing." : "Previous state restored.");
        }, ct);
}
