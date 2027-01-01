using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Constants;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview;

/// <summary>
/// Shared helper for provisioning custom die blueprints and trial dies during technical feasibility reviews
/// without auto-assigning RequiredDieId so engineers always select qualified dies manually.
/// </summary>
internal static class TechnicalFeasibilityToolingHelper
{
    public static async Task EnsureBlueprintAndTrialDieAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.TechnicalFeasibilityReview review,
        Domain.Entities.Core.SalesOrderItem orderItem,
        int confirmedProfileId,
        bool isManualDieSelected,
        int userId,
        CancellationToken cancellationToken,
        IDocumentNumberGenerator? docNoGenerator = null)
    {
        int effectiveUserId = userId > 0 ? userId : 1;

        if (confirmedProfileId <= 0)
        {
            if (orderItem.ProfileId.HasValue && orderItem.ProfileId.Value > 0)
            {
                confirmedProfileId = orderItem.ProfileId.Value;
            }
            else
            {
                var parentSo = await context.SalesOrder.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == orderItem.SalesOrderId && !s.IsDelete, cancellationToken);
                string soPrefix = parentSo != null && !string.IsNullOrWhiteSpace(parentSo.OrderNo)
                    ? parentSo.OrderNo.Trim().Replace(" ", "-")
                    : $"SO-{orderItem.SalesOrderId}";
                string candidateCode = $"PR-{soPrefix}-L{orderItem.LineNo}";

                var existingProf = await context.ProfileMaster
                    .FirstOrDefaultAsync(p => p.BranchId == review.BranchId && p.ProfileCode == candidateCode && !p.IsDelete, cancellationToken);

                if (existingProf != null)
                {
                    confirmedProfileId = existingProf.Id;
                }
                else
                {
                    var newProfile = new Domain.Entities.Core.ProfileMaster
                    {
                        BranchId = review.BranchId,
                        ItemId = orderItem.ItemId > 0 ? orderItem.ItemId : 1,
                        ProfileCode = candidateCode,
                        ProfileName = !string.IsNullOrWhiteSpace(orderItem.CustomerSpecification)
                            ? orderItem.CustomerSpecification.Trim()
                            : $"Custom Profile for {soPrefix} Line #{orderItem.LineNo}",
                        DrawingNumber = !string.IsNullOrWhiteSpace(orderItem.DrawingRevision) ? orderItem.DrawingRevision.Trim() : null,
                        DrawingImage = !string.IsNullOrWhiteSpace(orderItem.DrawingDocumentPath) ? orderItem.DrawingDocumentPath.Trim() : review.ReportDocumentPath,
                        AlloyId = (orderItem.AlloyId.HasValue && orderItem.AlloyId.Value > 0) ? orderItem.AlloyId.Value : (review.RequiredAlloyId ?? 1),
                        TemperId = orderItem.TemperId,
                        IsCustomProfile = true,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = effectiveUserId,
                        CreatedOn = DateTime.UtcNow,
                        UpdatedBy = effectiveUserId,
                        UpdatedOn = DateTime.UtcNow
                    };
                    context.ProfileMaster.Add(newProfile);
                    await context.SaveChangesAsync(cancellationToken);
                    confirmedProfileId = newProfile.Id;
                }
            }
        }

        var existingBlueprint = await context.DieBluePrints
            .FirstOrDefaultAsync(b => b.TechnicalFeasibilityReviewId == review.Id && !b.IsDelete, cancellationToken);

        if (existingBlueprint != null)
        {
            existingBlueprint.ProfileId = confirmedProfileId;
            existingBlueprint.UpdatedBy = effectiveUserId;
            existingBlueprint.UpdatedOn = DateTime.UtcNow;
            return;
        }

        if (isManualDieSelected)
        {
            return;
        }

        var profile = await context.ProfileMaster.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == confirmedProfileId && !p.IsDelete, cancellationToken);
        string profileCode = !string.IsNullOrWhiteSpace(profile?.ProfileCode) ? profile.ProfileCode.Trim() : $"PR-{confirmedProfileId}";

        var trialStatus = await context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == StatusConstants.Groups.Die && s.StatusCode == StatusConstants.Codes.Trial && !s.IsDelete && (s.BranchId == review.BranchId || s.BranchId == 1 || s.BranchId == null))
            .OrderByDescending(s => s.BranchId == review.BranchId)
            .FirstOrDefaultAsync(cancellationToken);
        if (trialStatus == null)
        {
            throw new InvalidOperationException($"Status '{StatusConstants.Groups.Die}/{StatusConstants.Codes.Trial}' is missing in StatusMaster.");
        }

        string dieCode = await GenerateUniqueDieCodeAsync(context, review.BranchId, confirmedProfileId, profileCode, cancellationToken);

        var newDie = new Domain.Entities.Core.DieMaster
        {
            BranchId = review.BranchId,
            PlantId = review.PlantId,
            DieCode = dieCode,
            DieName = $"Extrusion Tooling for {profileCode}",
            ProfileId = confirmedProfileId,
            CavityCount = 1,
            DieType = "Hollow",
            IsCustomDie = true,
            StatusId = trialStatus.Id,
            IsQaVerified = false,
            IsActive = false,
            IsDelete = false,
            CreatedBy = effectiveUserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = effectiveUserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.DieMaster.Add(newDie);
        await context.SaveChangesAsync(cancellationToken);

        // Keep Technical Review in PENDING status while new die/profile tooling is in progress
        var pendingReviewStatus = await context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == StatusConstants.Groups.TechnicalReview && s.StatusCode == StatusConstants.Codes.Pending && !s.IsDelete && (s.BranchId == review.BranchId || s.BranchId == 1 || s.BranchId == null))
            .OrderByDescending(s => s.BranchId == review.BranchId)
            .FirstOrDefaultAsync(cancellationToken);
        if (pendingReviewStatus != null)
        {
            review.StatusId = pendingReviewStatus.Id;
            review.UpdatedBy = effectiveUserId;
            review.UpdatedOn = DateTime.UtcNow;
        }

        var devNo = await GenerateUniqueDevelopmentNoAsync(context, review.BranchId, cancellationToken, docNoGenerator);

        var devStatus = await context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == StatusConstants.Groups.DieDevelopment &&
                       s.StatusCode == StatusConstants.Codes.Pending &&
                       !s.IsDelete && (s.BranchId == review.BranchId || s.BranchId == 1 || s.BranchId == null))
            .OrderByDescending(s => s.BranchId == review.BranchId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? await context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == StatusConstants.Groups.DieDevelopment &&
                           (s.StatusCode == StatusConstants.Codes.Draft || s.StatusCode == StatusConstants.Codes.InDesign) &&
                           !s.IsDelete && (s.BranchId == review.BranchId || s.BranchId == 1 || s.BranchId == null))
                .OrderByDescending(s => s.BranchId == review.BranchId)
                .FirstOrDefaultAsync(cancellationToken);
        if (devStatus == null)
        {
            throw new InvalidOperationException($"Status '{StatusConstants.Groups.DieDevelopment}/{StatusConstants.Codes.Pending}' is missing in StatusMaster.");
        }

        var blueprint = new Domain.Entities.Core.DieBluePrints
        {
            DevelopmentNo = devNo,
            BranchId = review.BranchId,
            PlantId = review.PlantId,
            DieBluePrintsImage = !string.IsNullOrWhiteSpace(orderItem.DrawingDocumentPath)
                ? orderItem.DrawingDocumentPath
                : review.ReportDocumentPath,
            TechnicalFeasibilityReviewId = review.Id,
            ProfileId = confirmedProfileId,
            DieId = newDie.Id,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = review.ReviewedByEmployeeId > 0 ? review.ReviewedByEmployeeId : effectiveUserId,
            StatusId = devStatus.Id,
            RequiredDate = DateTime.UtcNow.AddDays(14),
            Remarks = $"Auto-generated tooling development case for Technical Review {review.ReviewNo} (Sales Order line #{orderItem.LineNo}).",
            IsActive = true,
            IsDelete = false,
            CreatedBy = effectiveUserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = effectiveUserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.DieBluePrints.Add(blueprint);
        await context.SaveChangesAsync(cancellationToken);
    }

    public static async Task EnsurePendingProductionOrderAsync(
        IApplicationDbContext context,
        Domain.Entities.Core.TechnicalFeasibilityReview review,
        Domain.Entities.Core.SalesOrderItem orderItem,
        int userId,
        CancellationToken cancellationToken,
        IDocumentNumberGenerator? docNoGenerator = null)
    {
        int effectiveUserId = userId > 0 ? userId : 1;

        bool poAlreadyExists = await context.ProductionOrderItem.AsNoTracking()
            .AnyAsync(pi => !pi.IsDelete && pi.SalesOrderItemId == orderItem.Id, cancellationToken);
        if (poAlreadyExists)
        {
            return;
        }

        var pendingPoStatus = await context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == StatusConstants.Groups.ProductionOrder
                        && (s.StatusCode == StatusConstants.Codes.Pending || s.StatusCode == StatusConstants.Codes.Draft)
                        && !s.IsDelete && s.IsActive
                        && (s.BranchId == review.BranchId || s.BranchId == 1 || s.BranchId == null))
            .OrderByDescending(s => s.StatusCode == StatusConstants.Codes.Pending)
            .ThenByDescending(s => s.BranchId == review.BranchId)
            .FirstOrDefaultAsync(cancellationToken);

        if (pendingPoStatus == null)
        {
            return;
        }

        var parentSo = await context.SalesOrder.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == orderItem.SalesOrderId && !s.IsDelete, cancellationToken);

        var now = DateTime.UtcNow;
        string poNo;
        if (docNoGenerator != null)
        {
            poNo = await docNoGenerator.NextAsync(review.BranchId, review.PlantId, "PO", now.ToString("yyyyMM"), 4, cancellationToken);
        }
        else
        {
            var poCount = await context.ProductionOrder.CountAsync(p => p.BranchId == review.BranchId, cancellationToken);
            poNo = $"PO-{now:yyyyMM}-{(poCount + 1):D4}";
        }

        var po = new Domain.Entities.Core.ProductionOrder
        {
            BranchId = review.BranchId,
            PlantId = review.PlantId,
            ProductionOrderNo = poNo,
            SalesOrderId = orderItem.SalesOrderId,
            OrderType = "MAKE_TO_ORDER",
            PlannedStartDateTime = now,
            PlannedFinishDateTime = parentSo?.RequiredDeliveryDate ?? now.AddDays(7),
            StatusId = pendingPoStatus.Id,
            IsActive = true,
            IsDelete = false,
            CreatedBy = effectiveUserId,
            CreatedOn = now,
            UpdatedBy = effectiveUserId,
            UpdatedOn = now
        };

        context.ProductionOrder.Add(po);
        await context.SaveChangesAsync(cancellationToken);

        int routeId = review.RequiredProcessRouteId ?? 0;
        if (routeId <= 0)
        {
            routeId = await context.ProcessRouteMaster.AsNoTracking()
                .Where(r => r.BranchId == review.BranchId && !r.IsDelete && r.IsActive)
                .Select(r => r.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var poItem = new Domain.Entities.Core.ProductionOrderItem
        {
            ProductionOrderId = po.Id,
            LineNo = 1,
            SalesOrderItemId = orderItem.Id,
            TechnicalFeasibilityReviewId = review.Id,
            ItemId = orderItem.ItemId,
            ProfileId = orderItem.ProfileId,
            AlloyId = review.RequiredAlloyId ?? orderItem.AlloyId,
            TemperId = review.RequiredTemperId ?? orderItem.TemperId,
            RequiredLengthMm = orderItem.RequiredLengthMm,
            DieId = review.RequiredDieId,
            BOMId = review.RequiredBOMId,
            ProcessRouteId = routeId,
            FinishMasterId = review.RequiredFinishMasterId ?? orderItem.FinishMasterId,
            PlannedQuantity = orderItem.OrderQuantity,
            UomId = orderItem.UomId,
            DrawingRevision = orderItem.DrawingRevision,
            Remarks = $"Auto-generated from Technical Review {review.ReviewNo}.",
            IsActive = true,
            IsDelete = false,
            CreatedBy = effectiveUserId,
            CreatedOn = now,
            UpdatedBy = effectiveUserId,
            UpdatedOn = now
        };

        context.ProductionOrderItem.Add(poItem);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task<string> GenerateUniqueDieCodeAsync(
        IApplicationDbContext context,
        int branchId,
        int profileId,
        string profileCode,
        CancellationToken cancellationToken)
    {
        var count = await context.DieMaster.CountAsync(d => d.BranchId == branchId && d.ProfileId == profileId && !d.IsDelete, cancellationToken);
        for (int offset = 0; offset < 100; offset++)
        {
            int seq = count + offset;
            string suffix = seq < 26 ? ((char)('A' + seq)).ToString() : (seq + 1).ToString();
            string candidate = $"DIE-{profileCode}-{suffix}";
            bool exists = await context.DieMaster.AnyAsync(d => d.BranchId == branchId && d.DieCode == candidate && !d.IsDelete, cancellationToken);
            if (!exists)
                return candidate;
        }
        return $"DIE-{profileCode}-{DateTime.UtcNow:yyyyMMddHHmmss}";
    }

    private static async Task<string> GenerateUniqueDevelopmentNoAsync(
        IApplicationDbContext context,
        int branchId,
        CancellationToken cancellationToken,
        IDocumentNumberGenerator? docNoGenerator = null)
    {
        if (docNoGenerator != null)
        {
            return await docNoGenerator.NextAsync(branchId, 0, "DEV", DateTime.UtcNow.ToString("yyyyMM"), 4, cancellationToken);
        }
        var bpCount = await context.DieBluePrints.CountAsync(b => b.BranchId == branchId, cancellationToken);
        for (int offset = 1; offset <= 100; offset++)
        {
            string candidate = $"DEV-{DateTime.UtcNow:yyyyMM}-{bpCount + offset:D4}";
            bool exists = await context.DieBluePrints.AnyAsync(b => b.BranchId == branchId && b.DevelopmentNo == candidate && !b.IsDelete, cancellationToken);
            if (!exists)
                return candidate;
        }
        return $"DEV-{DateTime.UtcNow:yyyyMMddHHmmss}";
    }
}
