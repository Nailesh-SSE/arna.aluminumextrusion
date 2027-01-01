using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Constants;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Common.Workflows;

public sealed class WorkflowGuardService : IWorkflowGuardService
{
    private static readonly WorkflowCapability FullAccess = new(true, true, true, null);
    private readonly IApplicationDbContext _context;
    private readonly IStatusLookupService _statusLookup;

    public WorkflowGuardService(IApplicationDbContext context, IStatusLookupService statusLookup)
    {
        _context = context;
        _statusLookup = statusLookup;
    }

    // ---------------------------------------------------------
    // FLOW 1: SalesOrder
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetSalesOrderCapabilityAsync(int salesOrderId, CancellationToken cancellationToken = default)
        => (await GetSalesOrderCapabilitiesAsync(new[] { salesOrderId }, cancellationToken)).GetValueOrDefault(salesOrderId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetSalesOrderCapabilitiesAsync(IReadOnlyCollection<int> salesOrderIds, CancellationToken cancellationToken = default)
    {
        var result = salesOrderIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var reviewStatuses = await (from soi in _context.SalesOrderItem.AsNoTracking()
                                    join r in _context.TechnicalFeasibilityReview.AsNoTracking() on soi.Id equals r.SalesOrderItemId
                                    where !soi.IsDelete && !r.IsDelete && ids.Contains(soi.SalesOrderId)
                                    select new { soi.SalesOrderId, r.StatusId })
            .ToListAsync(cancellationToken);

        var poDirect = await _context.ProductionOrder.AsNoTracking()
            .Where(p => !p.IsDelete && p.SalesOrderId.HasValue && ids.Contains(p.SalesOrderId.Value))
            .Select(p => new { SalesOrderId = p.SalesOrderId!.Value, p.StatusId })
            .ToListAsync(cancellationToken);

        var poViaItem = await (from soi in _context.SalesOrderItem.AsNoTracking()
                               join poi in _context.ProductionOrderItem.AsNoTracking() on soi.Id equals poi.SalesOrderItemId
                               join po in _context.ProductionOrder.AsNoTracking() on poi.ProductionOrderId equals po.Id
                               where !soi.IsDelete && !poi.IsDelete && !po.IsDelete && ids.Contains(soi.SalesOrderId)
                               select new { soi.SalesOrderId, po.StatusId })
            .ToListAsync(cancellationToken);

        var codeMap = await LoadStatusCodeMapAsync(
            reviewStatuses.Select(x => x.StatusId)
                .Concat(poDirect.Select(x => x.StatusId))
                .Concat(poViaItem.Select(x => x.StatusId)),
            cancellationToken);

        var revLookup = reviewStatuses.ToLookup(x => x.SalesOrderId, x => x.StatusId);
        var poLookup = poDirect.Concat(poViaItem).ToLookup(x => x.SalesOrderId, x => x.StatusId);

        foreach (var id in ids)
        {
            var poLock = EvaluateNonPending(poLookup[id], codeMap, "Production Order");
            if (poLock != null) { result[id] = poLock; continue; }

            var revLock = EvaluateNonPending(revLookup[id], codeMap, "Technical Review");
            if (revLock != null) result[id] = revLock;
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 1: TechnicalFeasibilityReview
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetTechnicalReviewCapabilityAsync(int reviewId, CancellationToken cancellationToken = default)
        => (await GetTechnicalReviewCapabilitiesAsync(new[] { reviewId }, cancellationToken)).GetValueOrDefault(reviewId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetTechnicalReviewCapabilitiesAsync(IReadOnlyCollection<int> reviewIds, CancellationToken cancellationToken = default)
    {
        var result = reviewIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var reviews = await _context.TechnicalFeasibilityReview.AsNoTracking()
            .Where(r => !r.IsDelete && ids.Contains(r.Id))
            .Select(r => new { r.Id, r.SalesOrderItemId, r.StatusId })
            .ToListAsync(cancellationToken);

        if (reviews.Count == 0) return result;

        var soiIds = reviews.Select(r => r.SalesOrderItemId).Distinct().ToList();
        var poViaReview = await (from pi in _context.ProductionOrderItem.AsNoTracking()
                                 join p in _context.ProductionOrder.AsNoTracking() on pi.ProductionOrderId equals p.Id
                                 where !pi.IsDelete && !p.IsDelete && (pi.TechnicalFeasibilityReviewId.HasValue && ids.Contains(pi.TechnicalFeasibilityReviewId.Value) || (pi.SalesOrderItemId.HasValue && soiIds.Contains(pi.SalesOrderItemId.Value)))
                                 select new { pi.TechnicalFeasibilityReviewId, pi.SalesOrderItemId, p.StatusId })
            .ToListAsync(cancellationToken);

        var blueprints = await _context.DieBluePrints.AsNoTracking()
            .Where(b => !b.IsDelete && ids.Contains(b.TechnicalFeasibilityReviewId))
            .Select(b => new { b.TechnicalFeasibilityReviewId, b.StatusId })
            .ToListAsync(cancellationToken);

        var codeMap = await LoadStatusCodeMapAsync(
            reviews.Select(r => r.StatusId)
                .Concat(poViaReview.Select(p => p.StatusId))
                .Concat(blueprints.Select(b => b.StatusId)),
            cancellationToken);

        var bpLookup = blueprints.ToLookup(b => b.TechnicalFeasibilityReviewId, b => b.StatusId);

        foreach (var rev in reviews)
        {
            var matchedPoStatuses = poViaReview
                .Where(p => p.TechnicalFeasibilityReviewId == rev.Id || (p.TechnicalFeasibilityReviewId == null && p.SalesOrderItemId == rev.SalesOrderItemId))
                .Select(p => p.StatusId)
                .ToList();

            var poLock = EvaluateNonPending(matchedPoStatuses, codeMap, "Production Order");
            if (poLock != null)
            {
                result[rev.Id] = poLock;
                continue;
            }

            var trCode = codeMap.GetValueOrDefault(rev.StatusId);
            if (string.Equals(trCode, StatusConstants.Codes.Pass, StringComparison.OrdinalIgnoreCase)
                || string.Equals(trCode, "TR_PASS", StringComparison.OrdinalIgnoreCase)
                || string.Equals(trCode, StatusConstants.Codes.Approved, StringComparison.OrdinalIgnoreCase))
            {
                result[rev.Id] = new WorkflowCapability(
                    false,
                    false,
                    false,
                    "Approved Technical Review cannot be edited, deactivated, or deleted. Use Revert or Restart to recover.");
                continue;
            }

            var bpLock = EvaluateNonPending(bpLookup[rev.Id], codeMap, "Die Blueprint");
            if (bpLock != null)
            {
                // If TR itself is still Pending while Die Blueprint has moved ahead, engineer still needs Edit to attach approved Die/BOM/Profile,
                // but technical baseline & Delete are locked.
                bool isTrStillPending = IsPendingCode(trCode) || string.Equals(trCode, StatusConstants.Codes.Manufacture, StringComparison.OrdinalIgnoreCase);
                result[rev.Id] = isTrStillPending
                    ? new WorkflowCapability(true, false, false, "Downstream Die Blueprint has moved past Pending; deletion is locked until resolved.")
                    : bpLock;
            }
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 1: DieBluePrints
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetDieBluePrintsCapabilityAsync(int bluePrintId, CancellationToken cancellationToken = default)
        => (await GetDieBluePrintsCapabilitiesAsync(new[] { bluePrintId }, cancellationToken)).GetValueOrDefault(bluePrintId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetDieBluePrintsCapabilitiesAsync(IReadOnlyCollection<int> bluePrintIds, CancellationToken cancellationToken = default)
    {
        var result = bluePrintIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var bps = await _context.DieBluePrints.AsNoTracking()
            .Where(b => !b.IsDelete && ids.Contains(b.Id))
            .Select(b => new { b.Id, b.BranchId, b.DevelopmentNo, b.StatusId, b.DieId })
            .ToListAsync(cancellationToken);

        var dieIds = bps.Where(b => b.DieId.HasValue && b.DieId.Value > 0).Select(b => b.DieId!.Value).Distinct().ToList();
        var devNos = bps.Where(b => !string.IsNullOrWhiteSpace(b.DevelopmentNo)).Select(b => b.DevelopmentNo).Distinct().ToList();
        var preps = (dieIds.Count == 0 && devNos.Count == 0)
            ? new List<(int BranchId, int DieId, string? ProofReference, int StatusId)>()
            : (await _context.DiePreparation.AsNoTracking()
                .Where(p => !p.IsDelete &&
                    ((dieIds.Count > 0 && dieIds.Contains(p.DieId)) ||
                     (devNos.Count > 0 && p.ProofReference != null && devNos.Contains(p.ProofReference))))
                .Select(p => new { p.BranchId, p.DieId, p.ProofReference, p.StatusId })
                .ToListAsync(cancellationToken))
                .Select(x => (x.BranchId, x.DieId, x.ProofReference, x.StatusId)).ToList();

        var codeMap = await LoadStatusCodeMapAsync(bps.Select(b => b.StatusId).Concat(preps.Select(p => p.StatusId)), cancellationToken);

        foreach (var bp in bps)
        {
            var bpCode = codeMap.GetValueOrDefault(bp.StatusId);
            bool canToggleActive = !IsLockedDieActiveState(bpCode);

            if (string.Equals(bpCode, StatusConstants.Codes.Correction, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(bpCode, StatusConstants.Codes.UnderCorrection, StringComparison.OrdinalIgnoreCase))
            {
                result[bp.Id] = new WorkflowCapability(true, false, false, $"Blueprint is in '{bpCode}'; cannot deactivate.");
                continue;
            }

            var linkedPreps = preps
                .Where(p => p.BranchId == bp.BranchId &&
                    ((bp.DieId.HasValue && bp.DieId.Value > 0 && p.DieId == bp.DieId.Value) ||
                     (!string.IsNullOrWhiteSpace(bp.DevelopmentNo) && string.Equals(p.ProofReference, bp.DevelopmentNo, StringComparison.OrdinalIgnoreCase))))
                .ToList();
            var cap = EvaluateNonPending(linkedPreps.Select(p => p.StatusId), codeMap, "Die Preparation") ?? FullAccess;
            if (linkedPreps.Count > 0 || bpCode is "COMPLETED" or "APPROVED" or "CANCELLED")
                cap = cap with { CanDelete = false, ActionLockReason = cap.ActionLockReason ?? (linkedPreps.Count > 0 ? "Cannot delete Die Blueprint because a linked Die Preparation exists." : null) };
            result[bp.Id] = canToggleActive
                ? cap
                : cap with { CanToggleActive = false, ActionLockReason = cap.ActionLockReason ?? $"Cannot deactivate Die Blueprint while status is '{bpCode}'." };
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 1: DiePreparation
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetDiePreparationCapabilityAsync(int preparationId, CancellationToken cancellationToken = default)
        => (await GetDiePreparationCapabilitiesAsync(new[] { preparationId }, cancellationToken)).GetValueOrDefault(preparationId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetDiePreparationCapabilitiesAsync(IReadOnlyCollection<int> preparationIds, CancellationToken cancellationToken = default)
    {
        var result = preparationIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var preps = await _context.DiePreparation.AsNoTracking()
            .Where(p => !p.IsDelete && ids.Contains(p.Id))
            .Select(p => new { p.Id, p.StatusId })
            .ToListAsync(cancellationToken);

        var trials = await _context.DieTrial.AsNoTracking()
            .Where(t => !t.IsDelete && ids.Contains(t.DiePreparationId))
            .Select(t => new { t.DiePreparationId, t.ResultStatusId })
            .ToListAsync(cancellationToken);

        var codeMap = await LoadStatusCodeMapAsync(preps.Select(p => p.StatusId).Concat(trials.Select(t => t.ResultStatusId)), cancellationToken);
        var trialLookup = trials.ToLookup(t => t.DiePreparationId, t => t.ResultStatusId);

        foreach (var prep in preps)
        {
            var prepCode = codeMap.GetValueOrDefault(prep.StatusId);
            bool canToggleActive = !IsLockedDieActiveState(prepCode);

            if (IsLockedDieActiveState(prepCode))
            {
                result[prep.Id] = new WorkflowCapability(true, false, false, $"Die Preparation is in '{prepCode}'; cannot deactivate.");
                continue;
            }

            var cap = EvaluateNonPending(trialLookup[prep.Id], codeMap, "Die Trial") ?? FullAccess;
            if (trialLookup.Contains(prep.Id) || prepCode is "COMPLETED" or "TRIAL_READY" or "CANCELLED")
                cap = cap with { CanDelete = false };
            result[prep.Id] = canToggleActive
                ? cap
                : cap with { CanToggleActive = false, ActionLockReason = cap.ActionLockReason ?? $"Cannot deactivate Die Preparation while status is '{prepCode}'." };
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 1: DieTrial
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetDieTrialCapabilityAsync(int trialId, CancellationToken cancellationToken = default)
        => (await GetDieTrialCapabilitiesAsync(new[] { trialId }, cancellationToken)).GetValueOrDefault(trialId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetDieTrialCapabilitiesAsync(IReadOnlyCollection<int> trialIds, CancellationToken cancellationToken = default)
    {
        var result = trialIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var trials = await _context.DieTrial.AsNoTracking()
            .Where(t => !t.IsDelete && ids.Contains(t.Id))
            .Select(t => new { t.Id, t.ResultStatusId, t.RecoveryToken, t.RecoveryHistory, t.IsActive })
            .ToListAsync(cancellationToken);

        var codeMap = await LoadStatusCodeMapAsync(trials.Select(t => t.ResultStatusId), cancellationToken);
        foreach (var t in trials)
        {
            var code = codeMap.GetValueOrDefault(t.ResultStatusId);
            bool canToggleActive = !IsLockedDieActiveState(code);
            bool isApproved = string.Equals(code, StatusConstants.Codes.Approved, StringComparison.OrdinalIgnoreCase)
                           || string.Equals(code, StatusConstants.Codes.Pass, StringComparison.OrdinalIgnoreCase);

            if (t.RecoveryToken != null || (!t.IsActive && t.RecoveryHistory != null))
                result[t.Id] = new WorkflowCapability(false, false, false, "Recover the decision or complete preparation before editing.");
            else if (isApproved)
                result[t.Id] = new WorkflowCapability(false, false, false, "Approved Die Trial cannot be edited or deleted.");
            else if (code is "BROKEN" or "FAIL" or "CANCELLED")
                result[t.Id] = new WorkflowCapability(false, false, false, "Use the recovery process for a closed trial.");
            else if (!canToggleActive)
                result[t.Id] = new WorkflowCapability(true, true, false, $"Cannot deactivate Die Trial while status is '{code}'.");
            else
                result[t.Id] = FullAccess;
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 1: ProductionOrder
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetProductionOrderCapabilityAsync(int productionOrderId, CancellationToken cancellationToken = default)
        => (await GetProductionOrderCapabilitiesAsync(new[] { productionOrderId }, cancellationToken)).GetValueOrDefault(productionOrderId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetProductionOrderCapabilitiesAsync(IReadOnlyCollection<int> productionOrderIds, CancellationToken cancellationToken = default)
    {
        var result = productionOrderIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var reqs = await _context.MaterialRequest.AsNoTracking()
            .Where(r => !r.IsDelete && r.ProductionOrderId.HasValue && ids.Contains(r.ProductionOrderId.Value))
            .Select(r => new { PoId = r.ProductionOrderId!.Value, r.Id, r.StatusId })
            .ToListAsync(cancellationToken);

        var mrIds = reqs.Select(r => r.Id).Distinct().ToList();
        var mrToPo = reqs.GroupBy(r => r.Id).ToDictionary(g => g.Key, g => g.First().PoId);

        var resRows = mrIds.Count == 0
            ? new List<(int MrId, int StatusId)>()
            : (await (from mri in _context.MaterialRequestItem.AsNoTracking()
                      join res in _context.MaterialReservation.AsNoTracking() on mri.Id equals res.MaterialRequestItemId
                      where !mri.IsDelete && !res.IsDelete && mrIds.Contains(mri.MaterialRequestId)
                      select new { mri.MaterialRequestId, res.StatusId })
                .ToListAsync(cancellationToken))
                .Select(x => (MrId: x.MaterialRequestId, StatusId: x.StatusId)).ToList();

        var issues = await _context.MaterialIssue.AsNoTracking()
            .Where(i => !i.IsDelete && i.ProductionOrderId.HasValue && ids.Contains(i.ProductionOrderId.Value))
            .Select(i => new { PoId = i.ProductionOrderId!.Value, i.StatusId })
            .ToListAsync(cancellationToken);

        var ops = await (from op in _context.ProductionOperation.AsNoTracking()
                         join poi in _context.ProductionOrderItem.AsNoTracking() on op.ProductionOrderItemId equals poi.Id
                         where !op.IsDelete && !poi.IsDelete && ids.Contains(poi.ProductionOrderId)
                         select new { poi.ProductionOrderId, op.StatusId })
            .ToListAsync(cancellationToken);

        var codeMap = await LoadStatusCodeMapAsync(
            reqs.Select(x => x.StatusId)
                .Concat(resRows.Select(x => x.StatusId))
                .Concat(issues.Select(x => x.StatusId))
                .Concat(ops.Select(x => x.StatusId)),
            cancellationToken);

        var reqLookup = reqs.ToLookup(x => x.PoId, x => x.StatusId);
        var resLookup = resRows.Where(x => mrToPo.ContainsKey(x.MrId)).ToLookup(x => mrToPo[x.MrId], x => x.StatusId);
        var issueLookup = issues.ToLookup(x => x.PoId, x => x.StatusId);
        var opLookup = ops.ToLookup(x => x.ProductionOrderId, x => x.StatusId);

        foreach (var id in ids)
        {
            var downstream = reqLookup[id].Concat(resLookup[id]).Concat(issueLookup[id]).ToList();
            var lockCap = EvaluateNonPending(downstream, codeMap, "Material Reservation / Request / Issue");
            if (lockCap != null) { result[id] = lockCap; continue; }

            var opLock = EvaluateNonPending(opLookup[id], codeMap, "Production Operation");
            if (opLock != null) result[id] = opLock;
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 1: MaterialReservation
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetMaterialReservationCapabilityAsync(int reservationId, CancellationToken cancellationToken = default)
        => (await GetMaterialReservationCapabilitiesAsync(new[] { reservationId }, cancellationToken)).GetValueOrDefault(reservationId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetMaterialReservationCapabilitiesAsync(IReadOnlyCollection<int> reservationIds, CancellationToken cancellationToken = default)
    {
        var result = reservationIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var resRows = await _context.MaterialReservation.AsNoTracking()
            .Where(r => !r.IsDelete && ids.Contains(r.Id))
            .Select(r => new { r.Id, r.StatusId, r.MaterialRequestItemId })
            .ToListAsync(cancellationToken);

        var mriIds = resRows.Select(r => r.MaterialRequestItemId).Distinct().ToList();

        var siblingReservations = mriIds.Count == 0
            ? new List<(int MriId, int Id, int StatusId)>()
            : (await _context.MaterialReservation.AsNoTracking()
                .Where(c => !c.IsDelete && mriIds.Contains(c.MaterialRequestItemId))
                .Select(c => new { c.MaterialRequestItemId, c.Id, c.StatusId })
                .ToListAsync(cancellationToken))
                .Select(c => (MriId: c.MaterialRequestItemId, Id: c.Id, StatusId: c.StatusId)).ToList();

        var reqLinks = mriIds.Count == 0
            ? new List<(int MriId, int MrStatusId)>()
            : (await (from i in _context.MaterialRequestItem.AsNoTracking()
                      join r in _context.MaterialRequest.AsNoTracking() on i.MaterialRequestId equals r.Id
                      where !i.IsDelete && !r.IsDelete && mriIds.Contains(i.Id)
                      select new { i.Id, r.StatusId })
                .ToListAsync(cancellationToken))
                .Select(x => (MriId: x.Id, MrStatusId: x.StatusId)).ToList();

        var codeMap = await LoadStatusCodeMapAsync(
            resRows.Select(r => r.StatusId).Concat(siblingReservations.Select(c => c.StatusId)).Concat(reqLinks.Select(r => r.MrStatusId)),
            cancellationToken);

        var reqByMri = reqLinks.ToLookup(x => x.MriId, x => x.MrStatusId);
        var siblingByMri = siblingReservations.ToLookup(c => c.MriId);

        foreach (var r in resRows)
        {
            var siblingStatuses = siblingByMri[r.MaterialRequestItemId].Where(c => c.Id != r.Id).Select(c => c.StatusId);
            var reqLock = EvaluateNonPending(reqByMri[r.MaterialRequestItemId].Concat(siblingStatuses), codeMap, "Material Request / Split Reservation");
            if (reqLock != null)
            {
                result[r.Id] = reqLock;
                continue;
            }

            var selfCode = codeMap.GetValueOrDefault(r.StatusId);
            if (string.Equals(selfCode, StatusConstants.Codes.Fulfilled, StringComparison.OrdinalIgnoreCase))
                result[r.Id] = new WorkflowCapability(false, false, false, "Fulfilled Material Reservation cannot be edited or deleted.");
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 1: MaterialRequest
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetMaterialRequestCapabilityAsync(int requestId, CancellationToken cancellationToken = default)
        => (await GetMaterialRequestCapabilitiesAsync(new[] { requestId }, cancellationToken)).GetValueOrDefault(requestId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetMaterialRequestCapabilitiesAsync(IReadOnlyCollection<int> requestIds, CancellationToken cancellationToken = default)
    {
        var result = requestIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var issues = await _context.MaterialIssue.AsNoTracking()
            .Where(i => !i.IsDelete && i.MaterialRequestId.HasValue && ids.Contains(i.MaterialRequestId.Value))
            .Select(i => new { RequestId = i.MaterialRequestId!.Value, i.StatusId })
            .ToListAsync(cancellationToken);

        var codeMap = await LoadStatusCodeMapAsync(issues.Select(i => i.StatusId), cancellationToken);
        var issueLookup = issues.ToLookup(i => i.RequestId, i => i.StatusId);

        foreach (var id in ids)
        {
            var lockCap = EvaluateNonPending(issueLookup[id], codeMap, "Material Issue");
            if (lockCap != null) result[id] = lockCap;
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 1: MaterialIssue
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetMaterialIssueCapabilityAsync(int issueId, CancellationToken cancellationToken = default)
        => (await GetMaterialIssueCapabilitiesAsync(new[] { issueId }, cancellationToken)).GetValueOrDefault(issueId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetMaterialIssueCapabilitiesAsync(IReadOnlyCollection<int> issueIds, CancellationToken cancellationToken = default)
    {
        var result = issueIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var issues = await _context.MaterialIssue.AsNoTracking()
            .Where(i => !i.IsDelete && ids.Contains(i.Id))
            .Select(i => new { i.Id, i.StatusId })
            .ToListAsync(cancellationToken);

        var heating = await _context.BilletHeatingCharge.AsNoTracking()
            .Where(h => !h.IsDelete && ids.Contains(h.MaterialIssueId))
            .Select(h => new { h.MaterialIssueId, h.StatusId })
            .ToListAsync(cancellationToken);

        var codeMap = await LoadStatusCodeMapAsync(
            issues.Select(i => i.StatusId).Concat(heating.Select(h => h.StatusId)),
            cancellationToken);

        var heatLookup = heating.ToLookup(h => h.MaterialIssueId, h => h.StatusId);

        foreach (var iss in issues)
        {
            var selfCode = codeMap.GetValueOrDefault(iss.StatusId);
            if (string.Equals(selfCode, StatusConstants.Codes.Issued, StringComparison.OrdinalIgnoreCase))
            {
                result[iss.Id] = new WorkflowCapability(false, false, false, "Posted Material Issue cannot be edited or deleted.");
                continue;
            }

            var lockCap = EvaluateNonPending(heatLookup[iss.Id], codeMap, "Billet Heating");
            if (lockCap != null) result[iss.Id] = lockCap;
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 2 (Module 07): ProductionOperation
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetProductionOperationCapabilityAsync(int operationId, CancellationToken cancellationToken = default)
        => (await GetProductionOperationCapabilitiesAsync(new[] { operationId }, cancellationToken)).GetValueOrDefault(operationId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetProductionOperationCapabilitiesAsync(IReadOnlyCollection<int> operationIds, CancellationToken cancellationToken = default)
    {
        var result = operationIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var ops = await _context.ProductionOperation.AsNoTracking()
            .Where(o => !o.IsDelete && ids.Contains(o.Id))
            .Select(o => new { o.Id, o.StatusId })
            .ToListAsync(cancellationToken);

        var heating = await _context.BilletHeatingCharge.AsNoTracking()
            .Where(h => !h.IsDelete && h.ProductionOperationId.HasValue && ids.Contains(h.ProductionOperationId.Value))
            .Select(h => new { OpId = h.ProductionOperationId!.Value, h.StartTime, h.StatusId })
            .ToListAsync(cancellationToken);

        var runs = await _context.ExtrusionRun.AsNoTracking()
            .Where(r => !r.IsDelete && ids.Contains(r.ProductionOperationId))
            .Select(r => new { OpId = r.ProductionOperationId, r.StatusId })
            .ToListAsync(cancellationToken);

        var coolStarted = await _context.CoolingLog.AsNoTracking()
            .Where(c => !c.IsDelete && ids.Contains(c.ProductionOperationId) && (c.StartTime.HasValue || c.EndTime.HasValue || c.IsFinalConfirmation))
            .Select(c => c.ProductionOperationId).Distinct().ToListAsync(cancellationToken);
        var stretchStarted = await _context.StretchingLog.AsNoTracking()
            .Where(s => !s.IsDelete && ids.Contains(s.ProductionOperationId) && (s.StartTime.HasValue || s.EndTime.HasValue || s.IsFinalConfirmation))
            .Select(s => s.ProductionOperationId).Distinct().ToListAsync(cancellationToken);
        var cutStarted = await _context.CuttingLog.AsNoTracking()
            .Where(c => !c.IsDelete && ids.Contains(c.ProductionOperationId) && (c.StartTime.HasValue || c.EndTime.HasValue || c.IsFinalConfirmation))
            .Select(c => c.ProductionOperationId).Distinct().ToListAsync(cancellationToken);
        var outStarted = await _context.ProductionOutput.AsNoTracking()
            .Where(o => !o.IsDelete && ids.Contains(o.ProductionOperationId))
            .Select(o => o.ProductionOperationId).Distinct().ToListAsync(cancellationToken);

        var startedSet = coolStarted.Concat(stretchStarted).Concat(cutStarted).Concat(outStarted).ToHashSet();

        var codeMap = await LoadStatusCodeMapAsync(
            ops.Select(o => o.StatusId).Concat(heating.Select(h => h.StatusId)).Concat(runs.Select(r => r.StatusId)),
            cancellationToken);

        foreach (var op in ops)
        {
            var selfCode = codeMap.GetValueOrDefault(op.StatusId);
            if (selfCode is StatusConstants.Codes.Completed or StatusConstants.Codes.Cancelled)
            {
                result[op.Id] = new WorkflowCapability(false, false, false, $"Production Operation is already '{selfCode}'.");
                continue;
            }

            if (startedSet.Contains(op.Id) ||
                heating.Any(h => h.OpId == op.Id && (h.StartTime.HasValue || (!IsPendingCode(codeMap.GetValueOrDefault(h.StatusId)) && codeMap.GetValueOrDefault(h.StatusId) != StatusConstants.Codes.Cancelled))) ||
                runs.Any(r => r.OpId == op.Id && !IsPendingCode(codeMap.GetValueOrDefault(r.StatusId)) && codeMap.GetValueOrDefault(r.StatusId) != StatusConstants.Codes.Cancelled))
            {
                result[op.Id] = new WorkflowCapability(false, false, false, "Locked because shop-floor execution has already started.");
            }
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 2 (Module 07): JobCard
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetJobCardCapabilityAsync(int jobCardId, CancellationToken cancellationToken = default)
        => (await GetJobCardCapabilitiesAsync(new[] { jobCardId }, cancellationToken)).GetValueOrDefault(jobCardId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetJobCardCapabilitiesAsync(IReadOnlyCollection<int> jobCardIds, CancellationToken cancellationToken = default)
    {
        var result = jobCardIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var cards = await _context.JobCard.AsNoTracking()
            .Where(j => !j.IsDelete && ids.Contains(j.Id))
            .Select(j => new { j.Id, j.ProductionOrderId, j.StatusId })
            .ToListAsync(cancellationToken);

        var poIds = cards.Select(c => c.ProductionOrderId).Distinct().ToList();
        var heating = poIds.Count == 0
            ? new List<(int ProductionOrderId, DateTime? StartTime, int StatusId)>()
            : (await _context.BilletHeatingCharge.AsNoTracking()
                .Where(h => !h.IsDelete && poIds.Contains(h.ProductionOrderId))
                .Select(h => new { h.ProductionOrderId, h.StartTime, h.StatusId })
                .ToListAsync(cancellationToken))
                .Select(x => (ProductionOrderId: x.ProductionOrderId, StartTime: x.StartTime, StatusId: x.StatusId)).ToList();

        var codeMap = await LoadStatusCodeMapAsync(cards.Select(c => c.StatusId).Concat(heating.Select(h => h.StatusId)), cancellationToken);
        var heatLookup = heating.ToLookup(h => h.ProductionOrderId);

        foreach (var jc in cards)
        {
            var selfCode = codeMap.GetValueOrDefault(jc.StatusId);
            if (selfCode is StatusConstants.Codes.Completed or StatusConstants.Codes.Cancelled)
            {
                result[jc.Id] = new WorkflowCapability(false, false, false, $"Job Card is already '{selfCode}'.");
                continue;
            }

            if (heatLookup[jc.ProductionOrderId].Any(h => h.StartTime.HasValue || (!IsPendingCode(codeMap.GetValueOrDefault(h.StatusId)) && codeMap.GetValueOrDefault(h.StatusId) != StatusConstants.Codes.Cancelled)))
            {
                result[jc.Id] = new WorkflowCapability(false, false, false, "Locked because Billet Heating has already started for this Production Order.");
            }
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 2 (Module 07): BilletHeatingCharge
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetBilletHeatingCapabilityAsync(int heatingChargeId, CancellationToken cancellationToken = default)
        => (await GetBilletHeatingCapabilitiesAsync(new[] { heatingChargeId }, cancellationToken)).GetValueOrDefault(heatingChargeId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetBilletHeatingCapabilitiesAsync(IReadOnlyCollection<int> heatingChargeIds, CancellationToken cancellationToken = default)
    {
        var result = heatingChargeIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var charges = await _context.BilletHeatingCharge.AsNoTracking()
            .Where(h => !h.IsDelete && ids.Contains(h.Id))
            .Select(h => new { h.Id, h.StatusId })
            .ToListAsync(cancellationToken);

        var runLinks = await (from hi in _context.BilletHeatingChargeItem.AsNoTracking()
                              join ei in _context.ExtrusionRunItem.AsNoTracking() on hi.Id equals ei.BilletHeatingChargeItemId
                              join er in _context.ExtrusionRun.AsNoTracking() on ei.ExtrusionRunId equals er.Id
                              where !hi.IsDelete && !ei.IsDelete && !er.IsDelete && ids.Contains(hi.BilletHeatingChargeId)
                              select new { hi.BilletHeatingChargeId, er.StatusId })
            .ToListAsync(cancellationToken);

        var codeMap = await LoadStatusCodeMapAsync(charges.Select(c => c.StatusId).Concat(runLinks.Select(r => r.StatusId)), cancellationToken);
        var runLookup = runLinks.ToLookup(x => x.BilletHeatingChargeId, x => x.StatusId);

        foreach (var ch in charges)
        {
            var code = codeMap.GetValueOrDefault(ch.StatusId);
            if (code is StatusConstants.Codes.Completed or StatusConstants.Codes.Cancelled)
            {
                result[ch.Id] = new WorkflowCapability(false, false, false, $"Billet Heating Charge is '{code}'.");
                continue;
            }

            var runLock = EvaluateNonPending(runLookup[ch.Id], codeMap, "Extrusion Run");
            if (runLock != null) result[ch.Id] = runLock;
            else if (code != StatusConstants.Codes.Draft)
                result[ch.Id] = new WorkflowCapability(true, false, true, "Only DRAFT Billet Heating Charges can be deleted.");
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 2 (Module 07): ExtrusionRun
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetExtrusionRunCapabilityAsync(int extrusionRunId, CancellationToken cancellationToken = default)
        => (await GetExtrusionRunCapabilitiesAsync(new[] { extrusionRunId }, cancellationToken)).GetValueOrDefault(extrusionRunId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetExtrusionRunCapabilitiesAsync(IReadOnlyCollection<int> extrusionRunIds, CancellationToken cancellationToken = default)
    {
        var result = extrusionRunIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var runs = await _context.ExtrusionRun.AsNoTracking()
            .Where(r => !r.IsDelete && ids.Contains(r.Id))
            .Select(r => new { r.Id, r.StatusId })
            .ToListAsync(cancellationToken);

        var startedCool = await _context.CoolingLog.AsNoTracking()
            .Where(c => !c.IsDelete && ids.Contains(c.ExtrusionRunId) && (c.StartTime.HasValue || c.EndTime.HasValue || c.IsFinalConfirmation))
            .Select(c => c.ExtrusionRunId).Distinct().ToListAsync(cancellationToken);
        var startedStretch = await _context.StretchingLog.AsNoTracking()
            .Where(s => !s.IsDelete && ids.Contains(s.ExtrusionRunId) && (s.StartTime.HasValue || s.EndTime.HasValue || s.IsFinalConfirmation))
            .Select(s => s.ExtrusionRunId).Distinct().ToListAsync(cancellationToken);
        var downSet = startedCool.Concat(startedStretch).ToHashSet();

        var codeMap = await LoadStatusCodeMapAsync(runs.Select(r => r.StatusId), cancellationToken);
        foreach (var r in runs)
        {
            var code = codeMap.GetValueOrDefault(r.StatusId);
            if (code is StatusConstants.Codes.Completed or StatusConstants.Codes.Cancelled)
            {
                result[r.Id] = new WorkflowCapability(false, false, false, $"Extrusion Run is '{code}'.");
                continue;
            }
            if (downSet.Contains(r.Id))
            {
                result[r.Id] = new WorkflowCapability(false, false, false, "Locked because downstream Cooling or Stretching has already started.");
                continue;
            }
            if (code != StatusConstants.Codes.Draft)
                result[r.Id] = new WorkflowCapability(true, false, true, "Only DRAFT Extrusion Runs can be deleted.");
        }

        return result;
    }

    // ---------------------------------------------------------
    // FLOW 2 (Module 07): CoolingLog, StretchingLog, CuttingLog
    // ---------------------------------------------------------
    public async Task<WorkflowCapability> GetCoolingLogCapabilityAsync(int coolingLogId, CancellationToken cancellationToken = default)
        => (await GetCoolingLogCapabilitiesAsync(new[] { coolingLogId }, cancellationToken)).GetValueOrDefault(coolingLogId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetCoolingLogCapabilitiesAsync(IReadOnlyCollection<int> coolingLogIds, CancellationToken cancellationToken = default)
    {
        var result = coolingLogIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var logs = await _context.CoolingLog.AsNoTracking()
            .Where(c => !c.IsDelete && ids.Contains(c.Id))
            .Select(c => new { c.Id, c.ExtrusionRunId, c.EndTime, c.IsFinalConfirmation })
            .ToListAsync(cancellationToken);

        var runIds = logs.Select(l => l.ExtrusionRunId).Distinct().ToList();
        var startedStretchRuns = (await _context.StretchingLog.AsNoTracking()
            .Where(s => !s.IsDelete && runIds.Contains(s.ExtrusionRunId) && (s.StartTime.HasValue || s.EndTime.HasValue || s.IsFinalConfirmation))
            .Select(s => s.ExtrusionRunId).Distinct().ToListAsync(cancellationToken)).ToHashSet();

        foreach (var l in logs)
        {
            if (l.EndTime.HasValue || l.IsFinalConfirmation)
                result[l.Id] = new WorkflowCapability(false, false, false, "Completed Cooling Log cannot be edited or deleted.");
            else if (startedStretchRuns.Contains(l.ExtrusionRunId))
                result[l.Id] = new WorkflowCapability(false, false, false, "Locked because downstream Stretching has already started.");
        }
        return result;
    }

    public async Task<WorkflowCapability> GetStretchingLogCapabilityAsync(int stretchingLogId, CancellationToken cancellationToken = default)
        => (await GetStretchingLogCapabilitiesAsync(new[] { stretchingLogId }, cancellationToken)).GetValueOrDefault(stretchingLogId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetStretchingLogCapabilitiesAsync(IReadOnlyCollection<int> stretchingLogIds, CancellationToken cancellationToken = default)
    {
        var result = stretchingLogIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var logs = await _context.StretchingLog.AsNoTracking()
            .Where(s => !s.IsDelete && ids.Contains(s.Id))
            .Select(s => new { s.Id, s.ProductionOperationId, s.EndTime, s.IsFinalConfirmation })
            .ToListAsync(cancellationToken);

        var opIds = logs.Select(l => l.ProductionOperationId).Distinct().ToList();
        var opToPoi = await _context.ProductionOperation.AsNoTracking()
            .Where(o => opIds.Contains(o.Id) && !o.IsDelete)
            .ToDictionaryAsync(o => o.Id, o => o.ProductionOrderItemId, cancellationToken);
        var poiIds = opToPoi.Values.Distinct().ToList();
        var batchPoiIds = poiIds.Count == 0
            ? new HashSet<int>()
            : (await _context.ProductionBatch.AsNoTracking()
                .Where(b => !b.IsDelete && poiIds.Contains(b.ProductionOrderItemId))
                .Select(b => b.ProductionOrderItemId).Distinct().ToListAsync(cancellationToken)).ToHashSet();

        foreach (var l in logs)
        {
            if (l.EndTime.HasValue || l.IsFinalConfirmation)
                result[l.Id] = new WorkflowCapability(false, false, false, "Completed Stretching Log cannot be edited or deleted.");
            else if (opToPoi.TryGetValue(l.ProductionOperationId, out var poiId) && batchPoiIds.Contains(poiId))
                result[l.Id] = new WorkflowCapability(true, false, true, "Cannot delete Stretching Log after Production Batch creation.");
        }
        return result;
    }

    public async Task<WorkflowCapability> GetCuttingLogCapabilityAsync(int cuttingLogId, CancellationToken cancellationToken = default)
        => (await GetCuttingLogCapabilitiesAsync(new[] { cuttingLogId }, cancellationToken)).GetValueOrDefault(cuttingLogId, FullAccess);

    public async Task<Dictionary<int, WorkflowCapability>> GetCuttingLogCapabilitiesAsync(IReadOnlyCollection<int> cuttingLogIds, CancellationToken cancellationToken = default)
    {
        var result = cuttingLogIds.Distinct().ToDictionary(id => id, _ => FullAccess);
        if (result.Count == 0) return result;
        var ids = result.Keys.ToList();

        var logs = await _context.CuttingLog.AsNoTracking()
            .Where(c => !c.IsDelete && ids.Contains(c.Id))
            .Select(c => new { c.Id, c.EndTime, c.IsFinalConfirmation })
            .ToListAsync(cancellationToken);

        foreach (var l in logs)
        {
            if (l.EndTime.HasValue || l.IsFinalConfirmation)
                result[l.Id] = new WorkflowCapability(false, false, false, "Completed Cutting Log cannot be edited or deleted.");
        }
        return result;
    }

    // ---------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------
    private async Task<Dictionary<int, string>> LoadStatusCodeMapAsync(IEnumerable<int> statusIds, CancellationToken cancellationToken)
    {
        var distinct = statusIds.Where(id => id > 0).Distinct().ToList();
        if (distinct.Count == 0) return new Dictionary<int, string>();

        return await _context.StatusMaster.AsNoTracking()
            .Where(s => distinct.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.StatusCode, cancellationToken);
    }

    private static WorkflowCapability? EvaluateNonPending(
        IEnumerable<int> statusIds,
        Dictionary<int, string> codeMap,
        string stageName)
    {
        foreach (var statusId in statusIds.Distinct())
        {
            var code = codeMap.GetValueOrDefault(statusId);
            if (!IsPendingCode(code))
            {
                return new WorkflowCapability(
                    false,
                    false,
                    true,
                    $"Locked because downstream {stageName} is already '{code}'.");
            }
        }
        return null;
    }

    private static bool IsPendingCode(string? statusCode)
        => string.IsNullOrWhiteSpace(statusCode)
           || string.Equals(statusCode, StatusConstants.Codes.Pending, StringComparison.OrdinalIgnoreCase)
           || string.Equals(statusCode, StatusConstants.Codes.Draft, StringComparison.OrdinalIgnoreCase)
           || string.Equals(statusCode, StatusConstants.Codes.NotStarted, StringComparison.OrdinalIgnoreCase)
           || string.Equals(statusCode, StatusConstants.Codes.PendingReview, StringComparison.OrdinalIgnoreCase);

    private static bool IsLockedDieActiveState(string? statusCode)
        => string.Equals(statusCode, StatusConstants.Codes.Correction, StringComparison.OrdinalIgnoreCase)
           || string.Equals(statusCode, StatusConstants.Codes.UnderCorrection, StringComparison.OrdinalIgnoreCase)
           || string.Equals(statusCode, StatusConstants.Codes.Washing, StringComparison.OrdinalIgnoreCase)
           || string.Equals(statusCode, StatusConstants.Codes.Broken, StringComparison.OrdinalIgnoreCase);
}
