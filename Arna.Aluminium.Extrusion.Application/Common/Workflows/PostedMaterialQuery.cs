using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Common.Workflows;

/// <summary>Posted quantities count against demand even after their reservations are fulfilled.</summary>
internal static class PostedMaterialQuery
{
    public static IQueryable<MaterialIssueItem> ForRequest(
        IApplicationDbContext context, int branchId, int plantId, int requestId, int? excludedIssueId = null)
    {
        var postedStatuses = context.StatusMaster.AsNoTracking()
            .Where(status => status.StatusGroup == "MATERIAL_ISSUE")
            .Where(status => status.StatusCode == "ISSUED" || status.StatusCode == "COMPLETED")
            .Select(status => status.Id);

        var postedIssues = context.MaterialIssue.AsNoTracking()
            .Where(issue => issue.BranchId == branchId && issue.PlantId == plantId)
            .Where(issue => issue.MaterialRequestId == requestId && issue.IsActive && !issue.IsDelete)
            .Where(issue => postedStatuses.Contains(issue.StatusId));

        if (excludedIssueId.HasValue)
            postedIssues = postedIssues.Where(issue => issue.Id != excludedIssueId.Value);

        var issueIds = postedIssues.Select(issue => issue.Id);
        return context.MaterialIssueItem.AsNoTracking()
            .Where(line => line.IsActive && !line.IsDelete && line.MaterialRequestItemId.HasValue)
            .Where(line => issueIds.Contains(line.MaterialIssueId));
    }
}
