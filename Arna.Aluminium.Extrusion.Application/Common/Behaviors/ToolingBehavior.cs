using System.Text.Json;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Common.Behaviors;

public interface IToolingLock
{
    Task LockToolingAsync(CancellationToken ct);
}

internal record ToolingChange(string Kind, int Id, string? Before, string After);

public class ToolingBehavior<TRequest,TResponse>(IApplicationDbContext context)
    : IPipelineBehavior<TRequest,TResponse> where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var stage = request switch
        {
            CreateTechnicalFeasibilityReviewCommand or UpdateTechnicalFeasibilityReviewCommand => nameof(TechnicalFeasibilityReview),
            CreateDieBluePrintsCommand or UpdateDieBluePrintsCommand => nameof(DieBluePrints),
            CreateDiePreparationCommand or UpdateDiePreparationCommand => nameof(DiePreparation),
            _ => null
        };
        var module = typeof(TRequest).Namespace?.Split('.').Reverse().Skip(1).FirstOrDefault();
        if (context is not DbContext db || stage == null &&
            !(typeof(TRequest).Name.EndsWith("Command") && module is "TechnicalFeasibilityReview" or "DieBluePrints" or
                "DiePreparation" or "DieTrial" or "DieMaster" or "BillOfMaterial" or "ProductionOrder" or "SalesOrder"))
            return await next();

        return await context.ExecuteInTransactionAsync(async token =>
        {
            if (context is IToolingLock gate) await gate.LockToolingAsync(token);
            var duplicate = request switch
            {
                CreateTechnicalFeasibilityReviewCommand c => await context.TechnicalFeasibilityReview.AnyAsync(
                    r => r.SalesOrderItemId == c.Dto.SalesOrderItemId && !r.IsDelete && r.IsActive, token),
                CreateDieBluePrintsCommand c when c.Dto.TechnicalFeasibilityReviewId > 0 => await context.DieBluePrints.AnyAsync(
                    b => b.TechnicalFeasibilityReviewId == c.Dto.TechnicalFeasibilityReviewId && !b.IsDelete && b.IsActive, token),
                CreateDieTrialCommand c when c.Dto.RetestOfDieTrialId > 0 => await context.DieTrial.AnyAsync(
                    t => t.RetestOfDieTrialId == c.Dto.RetestOfDieTrialId && !t.IsDelete, token),
                CreateDieTrialCommand c when !(c.Dto.RetestOfDieTrialId > 0) => await context.DieTrial.AnyAsync(
                    t => t.DiePreparationId == c.Dto.DiePreparationId && !t.IsDelete, token),
                _ => false
            };
            if (duplicate)
                return (TResponse)(object)Result<int>.Failure("This stage already exists. Refresh and open the existing record.");
            // Repeated submissions must not replace the last recoverable decision.
            var released = request switch
            {
                UpdateDieBluePrintsCommand c when c.Dto.HasReadyForPreparation =>
                    await context.DieBluePrints.AnyAsync(b => b.Id == c.Dto.Id && b.HasReadyForPreparation && !b.IsDelete, token),
                UpdateDiePreparationCommand c when c.Dto.HasReadyForTrial =>
                    await context.DiePreparation.AnyAsync(p => p.Id == c.Dto.Id && p.HasReadyForTrial && !p.IsDelete, token),
                UpdateDieTrialCommand c => await context.DieTrial.AnyAsync(t => t.Id == c.Dto.Id && t.RecoveryToken != null, token),
                _ => false
            };
            if (released) return (TResponse)(object)Result.Failure("Decision already recorded. Refresh or recover the last decision.");
            if (stage == null) return await next();

            // Capture the first original values even when the handler saves several times for generated IDs.
            var originals = new Dictionary<BaseEntity,string?>();
            void Capture(object? sender, SavingChangesEventArgs args)
            {
                foreach (var entry in db.ChangeTracker.Entries<BaseEntity>())
                {
                    if (entry.State is not (EntityState.Added or EntityState.Modified) || originals.ContainsKey(entry.Entity)) continue;
                    if (entry.Entity is not (TechnicalFeasibilityReview or SalesOrderItem or SalesOrder or DieMaster or
                        DieBluePrints or DiePreparation or DieTrial or ProfileMaster or ProductionOrder or ProductionOrderItem)) continue;
                    originals.Add(entry.Entity, entry.State == EntityState.Added ? null :
                        JsonSerializer.Serialize(entry.OriginalValues.ToObject(), entry.Metadata.ClrType));
                }
            }
            db.SavingChanges += Capture;
            TResponse result;
            try { result = await next(); }
            finally { db.SavingChanges -= Capture; }
            if (result is Result { IsSuccess: false } || result is Result<int> { IsSuccess: false }) return result;
            var root = originals.Keys.FirstOrDefault(x => x.GetType().Name == stage);
            if (root == null) return result;
            var changes = originals.Select(pair => new ToolingChange(pair.Key.GetType().Name, pair.Key.Id,
                pair.Value, JsonSerializer.Serialize(pair.Key, pair.Key.GetType()))).ToArray();
            db.Add(new DieWorkflowDecision { Stage = stage, RecordId = root.Id, SavedUtc = DateTime.UtcNow,
                SavedBy = root.UpdatedBy ?? root.CreatedBy, Changes = JsonSerializer.Serialize(changes) });
            await db.SaveChangesAsync(token);
            return result;
        }, ct);
    }
}
