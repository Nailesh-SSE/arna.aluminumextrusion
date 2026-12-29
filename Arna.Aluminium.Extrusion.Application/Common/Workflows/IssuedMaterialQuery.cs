using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Common.Workflows;

/// <summary>Resolves posted issue lines to the production lines they can supply.</summary>
internal sealed class IssuedMaterialQuery(IApplicationDbContext context, int branchId, int plantId, int productionOrderId)
{
    internal sealed record IssuedLine(MaterialIssueItem Item, string IssueNumber, int ProductionOrderItemId, decimal Remaining);

    public async Task<List<IssuedLine>> GetAvailableLinesAsync(
        IReadOnlyCollection<int> orderLineIds,
        bool subtractHeatingAllocations,
        bool allowLegacyIssueWithoutRequest,
        CancellationToken cancellationToken)
    {
        var issues = await GetPostedIssues(allowLegacyIssueWithoutRequest)
            .Select(issue => new { issue.Id, issue.IssueNo, issue.MaterialRequestId })
            .ToDictionaryAsync(issue => issue.Id, cancellationToken);
        if (issues.Count == 0) return [];

        var issueIds = issues.Keys.ToArray();
        var issueItems = await context.MaterialIssueItem.AsNoTracking()
            .Where(item => issueIds.Contains(item.MaterialIssueId))
            .Where(item => item.IsActive && !item.IsDelete && item.IssuedQuantity > 0)
            .OrderBy(item => item.MaterialIssueId).ThenBy(item => item.LineNo).ThenBy(item => item.Id)
            .ToListAsync(cancellationToken);

        var requestIds = issues.Values.Where(issue => issue.MaterialRequestId.HasValue)
            .Select(issue => issue.MaterialRequestId!.Value).Distinct().ToArray();
        var requestItems = await context.MaterialRequestItem.AsNoTracking()
            .Where(item => requestIds.Contains(item.MaterialRequestId))
            .Select(item => new { item.Id, item.MaterialRequestId, item.ProductionOrderItemId,
                item.ItemId, item.UomId, item.IsActive, item.IsDelete })
            .ToDictionaryAsync(item => item.Id, cancellationToken);

        var requestsWithDetails = requestItems.Values.Select(item => item.MaterialRequestId).ToHashSet();
        var allocated = subtractHeatingAllocations
            ? await GetAllocatedQuantitiesAsync(issueItems.Select(item => item.Id).ToArray(), cancellationToken)
            : new Dictionary<int, decimal>();

        int? singleOrderLineId = orderLineIds.Count == 1 ? orderLineIds.Single() : null;
        var available = new List<IssuedLine>();
        foreach (var item in issueItems)
        {
            var remaining = item.IssuedQuantity - allocated.GetValueOrDefault(item.Id);
            if (remaining <= 0) continue;

            var issue = issues[item.MaterialIssueId];
            var orderLineId = singleOrderLineId;
            if (item.MaterialRequestItemId is int requestItemId)
            {
                if (!requestItems.TryGetValue(requestItemId, out var requestItem)) continue;
                if (!requestItem.IsActive || requestItem.IsDelete) continue;
                if (requestItem.MaterialRequestId != issue.MaterialRequestId) continue;
                if (requestItem.ItemId != item.ItemId || requestItem.UomId != item.UomId) continue;
                orderLineId = requestItem.ProductionOrderItemId ?? singleOrderLineId;
            }
            else if (issue.MaterialRequestId is int requestId && requestsWithDetails.Contains(requestId))
            {
                // A legacy header alone is sufficient only when there are no details and a single order line.
                continue;
            }

            if (orderLineId is int lineId && orderLineIds.Contains(lineId))
                available.Add(new IssuedLine(item, issue.IssueNo, lineId, remaining));
        }
        return available;
    }

    private IQueryable<MaterialIssue> GetPostedIssues(bool allowLegacyIssueWithoutRequest)
    {
        var issuedStatusIds = context.StatusMaster.AsNoTracking()
            .Where(status => status.BranchId == branchId && status.IsActive && !status.IsDelete)
            .Where(status => status.StatusGroup == "MATERIAL_ISSUE" && status.StatusCode == "ISSUED")
            .Select(status => status.Id);

        var requests = context.MaterialRequest.AsNoTracking()
            .Where(request => request.BranchId == branchId && request.PlantId == plantId)
            .Where(request => request.ProductionOrderId == productionOrderId);
        var activeRequests = requests.Where(request => request.IsActive && !request.IsDelete);

        return context.MaterialIssue.AsNoTracking()
            .Where(issue => issue.BranchId == branchId && issue.PlantId == plantId)
            .Where(issue => issue.ProductionOrderId == productionOrderId && issue.IsActive && !issue.IsDelete)
            .Where(issue => issuedStatusIds.Contains(issue.StatusId))
            .Where(issue => activeRequests.Any(request => request.Id == issue.MaterialRequestId) ||
                (allowLegacyIssueWithoutRequest && issue.MaterialRequestId == null && !requests.Any()));
    }

    private Task<Dictionary<int, decimal>> GetAllocatedQuantitiesAsync(int[] issueItemIds, CancellationToken cancellationToken)
    {
        return context.BilletHeatingChargeItem.AsNoTracking()
            .Where(item => issueItemIds.Contains(item.MaterialIssueItemId) && !item.IsDelete)
            .GroupBy(item => item.MaterialIssueItemId)
            .Select(group => new { IssueItemId = group.Key, Quantity = group.Sum(item => item.AllocatedQuantity) })
            .ToDictionaryAsync(total => total.IssueItemId, total => total.Quantity, cancellationToken);
    }
}
