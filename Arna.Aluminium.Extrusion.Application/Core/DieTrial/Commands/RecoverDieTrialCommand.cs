using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CoreEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core;

namespace Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;

public record RecoverDieTrialCommand(int Id, Guid Token, bool Restart, string Reason, int UserId) : IRequest<Result>;

public class RecoverDieTrialCommandHandler(IApplicationDbContext context) : IRequestHandler<RecoverDieTrialCommand, Result>
{
    private record Change(string Kind, int Id, string? NewPreparation,
        Dictionary<string, JsonElement> Before, Dictionary<string, JsonElement> After);

    // Stored with the outcome in the same SaveChanges. Never accept snapshots from the client.
    internal static void Capture(IApplicationDbContext context, CoreEntity.DieTrial trial)
    {
        if (context is not DbContext db || trial.DieId is not > 0) return;
        var changes = new List<Change>();
        foreach (var entry in db.ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State is not (EntityState.Modified or EntityState.Added)) continue;
            var kind = entry.Entity switch
            {
                CoreEntity.DieTrial t when t == trial => "trial",
                CoreEntity.DieMaster d when d.Id == trial.DieId => "die",
                CoreEntity.DiePreparation p when p.DieId == trial.DieId => "prep",
                CoreEntity.DieBluePrints b when b.DieId == trial.DieId => "blueprint",
                _ => null
            };
            if (kind == null) continue;
            var added = entry.State == EntityState.Added;
            var before = new Dictionary<string, JsonElement>();
            var after = new Dictionary<string, JsonElement>();
            foreach (var field in entry.Properties)
            {
                var name = field.Metadata.Name;
                if (name is "Id" or "CompanyId" or "RecoveryData" or "RecoveryHistory" or "RecoveryToken" or "CreatedOn") continue;
                if (!added && !field.IsModified && name != "UpdatedOn") continue;
                if (!added) before[name] = JsonSerializer.SerializeToElement(field.OriginalValue);
                after[name] = JsonSerializer.SerializeToElement(field.CurrentValue);
            }
            changes.Add(new(kind, added ? 0 : entry.Entity.Id,
                added && entry.Entity is CoreEntity.DiePreparation prep ? prep.PreparationNo : null, before, after));
        }
        if (!changes.Any(c => c.Kind == "trial")) return;
        trial.RecoveryData = JsonSerializer.Serialize(changes);
        trial.RecoveryToken = Guid.NewGuid();
    }

    public async Task<Result> Handle(RecoverDieTrialCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId <= 0 || string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Length > 500)
            return Result.Failure("Enter a reason of up to 500 characters.");
        try
        {
            return await context.ExecuteInTransactionAsync(async ct =>
            {
                var db = (DbContext)context;
                var trial = await context.DieTrial.SingleOrDefaultAsync(t => t.Id == request.Id && !t.IsDelete, ct);
                if (trial?.RecoveryToken != request.Token || trial.RecoveryData == null || trial.DieId is not > 0)
                    return Result.Failure("This outcome is no longer available for recovery. Refresh the list.");
                var die = await context.DieMaster.SingleOrDefaultAsync(d => d.Id == trial.DieId && !d.IsDelete, ct);
                var prep = await context.DiePreparation.SingleOrDefaultAsync(p => p.Id == trial.DiePreparationId && !p.IsDelete, ct);
                if (die == null || prep == null || prep.DieId != die.Id || die.BranchId != trial.BranchId ||
                    prep.BranchId != trial.BranchId || prep.PlantId != trial.PlantId)
                    return Result.Failure("The linked tooling has changed.");
                var changes = JsonSerializer.Deserialize<List<Change>>(trial.RecoveryData)!;
                var generated = changes.Where(c => c.NewPreparation != null).Select(c => c.NewPreparation!).ToList();
                var newerPreps = context.DiePreparation.Where(p => !p.IsDelete && p.DieId == die.Id && p.Id > prep.Id);
                if (generated.Count > 0) newerPreps = newerPreps.Where(p => !generated.Contains(p.PreparationNo));
                var capturedBlueprints = changes.Where(c => c.Kind == "blueprint").Select(c => c.Id).Append(0).ToArray();
                if (await context.DieBluePrints.AnyAsync(b => !b.IsDelete && b.DieId == die.Id && b.UpdatedOn > trial.UpdatedOn &&
                        !capturedBlueprints.Contains(b.Id), ct) ||
                    await context.ProductionOrderItem.AnyAsync(i => !i.IsDelete && (i.DieId == die.Id ||
                    (trial.TechnicalFeasibilityReviewId != null && i.TechnicalFeasibilityReviewId == trial.TechnicalFeasibilityReviewId)), ct) ||
                    await context.DieTrial.AnyAsync(t => !t.IsDelete && (t.RetestOfDieTrialId == trial.Id ||
                        (t.DieId == die.Id && t.Id > trial.Id)), ct) ||
                    await newerPreps.AnyAsync(ct) ||
                    await context.TechnicalFeasibilityReview.AnyAsync(r => !r.IsDelete && r.RequiredDieId == die.Id &&
                        (r.UpdatedOn > trial.UpdatedOn || context.StatusMaster.Any(s => s.Id == r.StatusId &&
                        (s.StatusCode == "PASS" || s.StatusCode == "TR_PASS" || s.StatusCode == "APPROVED"))), ct))
                    return Result.Failure("Later work or an approved review uses this die. Recovery is blocked.");

                var restore = new List<(BaseEntity Row, Change Change)>();
                foreach (var change in changes)
                {
                    BaseEntity? row = change.Kind switch
                    {
                        "trial" => trial,
                        "die" => die,
                        "prep" when change.NewPreparation != null => await context.DiePreparation.SingleOrDefaultAsync(
                            p => p.DieId == die.Id && p.PreparationNo == change.NewPreparation && !p.IsDelete, ct),
                        "prep" => await context.DiePreparation.SingleOrDefaultAsync(p => p.Id == change.Id && p.DieId == die.Id, ct),
                        "blueprint" => await context.DieBluePrints.SingleOrDefaultAsync(b => b.Id == change.Id && b.DieId == die.Id, ct),
                        _ => null
                    };
                    if (row == null || row.IsDelete || (change.NewPreparation != null &&
                        await context.DieTrial.AnyAsync(t => t.DiePreparationId == row.Id && !t.IsDelete, ct)))
                        return Result.Failure("Linked work has changed. Recovery is blocked.");
                    foreach (var (name, expected) in change.After)
                    {
                        var field = db.Entry(row).Property(name);
                        if (!Equals(field.CurrentValue, expected.Deserialize(field.Metadata.ClrType)))
                            return Result.Failure("The trial or tooling has been edited since this decision.");
                    }
                    restore.Add((row, change));
                }
                var statuses = await context.StatusMaster.AsNoTracking().Where(s => !s.IsDelete && s.IsActive &&
                    (s.BranchId == trial.BranchId || s.BranchId == 1 || s.BranchId == null) &&
                    (s.StatusCode == "PENDING" || s.StatusCode == "TRIAL"))
                    .OrderByDescending(s => s.BranchId == trial.BranchId).ToListAsync(ct);
                int? Status(string group, string code) => statuses.FirstOrDefault(s => s.StatusGroup == group && s.StatusCode == code)?.Id;
                var pending = Status("DIE_TRIAL", "PENDING");
                var ready = Status("DIE_PREPARATION", "PENDING");
                var trialStatus = Status("DIE", "TRIAL");
                if (pending == null || (request.Restart && (ready == null || trialStatus == null)))
                    return Result.Failure("Required pending or trial statuses are missing.");

                var now = DateTime.UtcNow;
                var previous = trial.ResultStatusId;
                foreach (var (row, change) in restore)
                {
                    foreach (var (name, value) in change.Before)
                    {
                        var field = db.Entry(row).Property(name);
                        field.CurrentValue = value.Deserialize(field.Metadata.ClrType);
                    }
                    if (change.NewPreparation != null) { row.IsActive = false; row.IsDelete = true; }
                    row.UpdatedOn = now;
                    row.UpdatedBy = request.UserId;
                }
                if (request.Restart || changes.Any(c => c.Kind == "trial" && c.Id == 0))
                {
                    trial.HasPass = trial.HasBrock = trial.IsDieBroken = trial.CorrectionRequired =
                        trial.DirectPreparationRequired = trial.RemakeRequired = false;
                    trial.ResultStatusId = pending.Value;
                    trial.ReasonCodeId = null;
                    trial.Remarks = null;
                    trial.IsActive = !request.Restart;
                }
                if (request.Restart)
                {
                    die.IsActive = false;
                    die.StatusId = trialStatus!.Value;
                    prep.StatusId = ready!.Value;
                    prep.IsActive = true;
                    prep.HasReadyForTrial = prep.IsBrokenDuringWashing = false;
                    prep.BreakdownReason = null;
                    prep.UpdatedOn = die.UpdatedOn = now;
                    prep.UpdatedBy = die.UpdatedBy = request.UserId;
                }
                trial.RecoveryHistory += JsonSerializer.Serialize(new { now, request.UserId, request.Restart,
                    request.Reason, previous, restored = trial.ResultStatusId, request.Token }) + "\n";
                trial.RecoveryToken = null;
                trial.RecoveryData = null;
                await context.SaveChangesAsync(ct);
                return Result.Success();
            }, cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure("Another worker changed this trial. Refresh before continuing.");
        }
    }
}
