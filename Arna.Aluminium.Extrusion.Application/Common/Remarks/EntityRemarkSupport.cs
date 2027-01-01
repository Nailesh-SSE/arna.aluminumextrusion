using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Common.Remarks;

public sealed record ResolvedRemarkTarget(
    bool Exists,
    bool IsDeleted,
    int BranchId,
    int? PlantId,
    string ReferenceNo);

public interface IRemarkEntityResolver
{
    Task<ResolvedRemarkTarget?> ResolveAsync(string entityName, int entityId, CancellationToken cancellationToken = default);
    Task<HashSet<string>> GetDeletedKeysAsync(IEnumerable<(string EntityName, int EntityId)> targets, CancellationToken cancellationToken = default);
}

public interface IEntityRemarkLogger
{
    Task LogIfChangedAsync(
        string moduleName,
        string entityName,
        int entityId,
        string? referenceNo,
        string? oldRemark,
        string? newRemark,
        int branchId,
        int? plantId,
        int userId,
        string remarkType = RemarkRegistry.Types.General,
        CancellationToken cancellationToken = default);
}

public sealed class RemarkEntityResolver : IRemarkEntityResolver
{
    private readonly IApplicationDbContext _context;

    public RemarkEntityResolver(IApplicationDbContext context) => _context = context;

    public async Task<ResolvedRemarkTarget?> ResolveAsync(string entityName, int entityId, CancellationToken cancellationToken = default)
    {
        if (entityId <= 0 || string.IsNullOrWhiteSpace(entityName))
            return null;

        return await ResolveCoreAsync(_context, entityName.Trim(), entityId, cancellationToken);
    }

    public async Task<HashSet<string>> GetDeletedKeysAsync(IEnumerable<(string EntityName, int EntityId)> targets, CancellationToken cancellationToken = default)
    {
        return await GetDeletedKeysCoreAsync(_context, targets, cancellationToken);
    }

    public static async Task<ResolvedRemarkTarget?> ResolveCoreAsync(IApplicationDbContext context, string entityName, int entityId, CancellationToken ct)
    {
        switch (entityName)
        {
            case RemarkRegistry.Entities.SalesOrder:
            {
                var e = await context.SalesOrder.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.OrderNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.TechnicalFeasibilityReview:
            {
                var e = await context.TechnicalFeasibilityReview.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.ReviewNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.MaterialRequest:
            {
                var e = await context.MaterialRequest.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.RequestNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.MaterialIssue:
            {
                var e = await context.MaterialIssue.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.IssueNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.ProductionOrder:
            {
                var e = await context.ProductionOrder.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.ProductionOrderNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.JobCard:
            {
                var e = await context.JobCard.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.JobCardNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.Supplier:
            {
                var e = await context.Supplier.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, Ref = x.SupplierCode }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, null, e.Ref);
            }
            case RemarkRegistry.Entities.DieBluePrints:
            {
                var e = await context.DieBluePrints.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.DevelopmentNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.DieTrial:
            {
                var e = await context.DieTrial.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.TrialNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.RawMaterialLot:
            {
                var e = await context.RawMaterialLot.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.LotNumber }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.GoodsReceipt:
            {
                var e = await context.GoodsReceipt.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.GoodsReceiptNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.InwardReturn:
            {
                var e = await context.InwardReturn.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.ReturnNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.BilletHeatingCharge:
            {
                var e = await context.BilletHeatingCharge.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.ChargeNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.CoolingLog:
            {
                var e = await context.CoolingLog.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, $"COOL-#{entityId}");
            }
            case RemarkRegistry.Entities.CuttingLog:
            {
                var e = await context.CuttingLog.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, $"CUT-#{entityId}");
            }
            case RemarkRegistry.Entities.ProductionRejection:
            {
                var e = await context.ProductionRejection.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, $"REJ-#{entityId}");
            }
            case RemarkRegistry.Entities.QualityCheck:
            {
                var e = await context.QualityCheck.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.CheckNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.ProductionQualityCheck:
            {
                var e = await context.ProductionQualityCheck.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.CheckNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.BillOfMaterial:
            {
                var e = await context.BillOfMaterial.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.BOMCode }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            case RemarkRegistry.Entities.ExtrusionRun:
            {
                var e = await context.ExtrusionRun.AsNoTracking().Where(x => x.Id == entityId).Select(x => new { x.IsDelete, x.BranchId, x.PlantId, Ref = x.RunNo }).FirstOrDefaultAsync(ct);
                return e == null ? null : new ResolvedRemarkTarget(true, e.IsDelete, e.BranchId, e.PlantId, e.Ref);
            }
            default:
                return null;
        }
    }

    public static async Task<HashSet<string>> GetDeletedKeysCoreAsync(
        IApplicationDbContext context,
        IEnumerable<(string EntityName, int EntityId)> targets,
        CancellationToken ct)
    {
        var deleted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var groups = targets.Where(t => t.EntityId > 0 && !string.IsNullOrWhiteSpace(t.EntityName))
            .GroupBy(t => t.EntityName, StringComparer.OrdinalIgnoreCase);

        foreach (var group in groups)
        {
            var ids = group.Select(x => x.EntityId).Distinct().ToList();
            List<int> deletedIds = group.Key switch
            {
                RemarkRegistry.Entities.SalesOrder => await context.SalesOrder.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.TechnicalFeasibilityReview => await context.TechnicalFeasibilityReview.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.MaterialRequest => await context.MaterialRequest.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.MaterialIssue => await context.MaterialIssue.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.ProductionOrder => await context.ProductionOrder.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.JobCard => await context.JobCard.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.Supplier => await context.Supplier.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.DieBluePrints => await context.DieBluePrints.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.DieTrial => await context.DieTrial.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.RawMaterialLot => await context.RawMaterialLot.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.GoodsReceipt => await context.GoodsReceipt.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.InwardReturn => await context.InwardReturn.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.BilletHeatingCharge => await context.BilletHeatingCharge.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.CoolingLog => await context.CoolingLog.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.CuttingLog => await context.CuttingLog.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.ProductionRejection => await context.ProductionRejection.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.QualityCheck => await context.QualityCheck.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.ProductionQualityCheck => await context.ProductionQualityCheck.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.BillOfMaterial => await context.BillOfMaterial.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                RemarkRegistry.Entities.ExtrusionRun => await context.ExtrusionRun.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsDelete).Select(x => x.Id).ToListAsync(ct),
                _ => new List<int>()
            };

            foreach (var id in deletedIds)
                deleted.Add($"{group.Key}:{id}");
        }

        return deleted;
    }
}

public sealed class EntityRemarkLogger : IEntityRemarkLogger
{
    private readonly IApplicationDbContext _context;

    public EntityRemarkLogger(IApplicationDbContext context) => _context = context;

    public Task LogIfChangedAsync(
        string moduleName,
        string entityName,
        int entityId,
        string? referenceNo,
        string? oldRemark,
        string? newRemark,
        int branchId,
        int? plantId,
        int userId,
        string remarkType = RemarkRegistry.Types.General,
        CancellationToken cancellationToken = default)
        => LogIfChangedCoreAsync(_context, moduleName, entityName, entityId, referenceNo, oldRemark, newRemark, branchId, plantId, userId, remarkType, cancellationToken);

    /// <summary>
    /// Appends an immutable EntityRemark record when a non-empty remark is created or modified.
    /// Safe to call directly from handlers without requiring extra constructor dependencies.
    /// </summary>
    public static async Task LogIfChangedCoreAsync(
        IApplicationDbContext context,
        string moduleName,
        string entityName,
        int entityId,
        string? referenceNo,
        string? oldRemark,
        string? newRemark,
        int branchId,
        int? plantId,
        int userId,
        string remarkType = RemarkRegistry.Types.General,
        CancellationToken ct = default)
    {
        var trimmedNew = newRemark?.Trim();
        if (string.IsNullOrWhiteSpace(trimmedNew) || entityId <= 0 || branchId <= 0)
            return;

        var trimmedOld = oldRemark?.Trim();
        if (string.Equals(trimmedOld, trimmedNew, StringComparison.Ordinal))
            return;

        var resolvedType = RemarkRegistry.Types.Normalize(remarkType);
        if (string.IsNullOrEmpty(resolvedType))
            resolvedType = RemarkRegistry.Types.General;

        int safeUserId = userId > 0 ? userId : 1;
        var companyId = await context.Branch.AsNoTracking()
            .Where(b => b.Id == branchId)
            .Select(b => b.CompanyId)
            .FirstOrDefaultAsync(ct);

        var entity = new EntityRemark
        {
            RemarkText = trimmedNew,
            UserId = safeUserId,
            CompanyId = companyId,
            BranchId = branchId,
            PlantId = plantId > 0 ? plantId : null,
            ModuleName = moduleName,
            EntityName = entityName,
            EntityId = entityId,
            EntityReferenceNo = string.IsNullOrWhiteSpace(referenceNo) ? null : referenceNo.Trim(),
            RemarkType = resolvedType,
            IsActive = true,
            IsDelete = false,
            CreatedBy = safeUserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = safeUserId,
            UpdatedOn = DateTime.UtcNow
        };

        await context.EntityRemark.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);
    }
}
