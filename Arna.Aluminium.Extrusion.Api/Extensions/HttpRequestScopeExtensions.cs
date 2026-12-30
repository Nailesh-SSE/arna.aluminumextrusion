using Arna.Aluminium.Extrusion.Application.AccessControl.Roles.Queries;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using MediatR;

namespace Arna.Aluminium.Extrusion.Api.Extensions;

public static class HttpRequestScopeExtensions
{
    public static int ResolveCompanyId(this HttpRequest request, int queryCompanyId = 0)
    {
        bool isGlobal = request.Headers["X-Is-Global"].ToString().Equals("true", StringComparison.OrdinalIgnoreCase);
        int.TryParse(request.Headers["X-Company-Id"].FirstOrDefault(), out int headerCompanyId);
        if (isGlobal)
            return queryCompanyId > 0 ? queryCompanyId : headerCompanyId;
        return headerCompanyId > 0 ? headerCompanyId : 0;
    }

    public static bool IsCompanyScoped(this HttpRequest request)
    {
        if (request.Headers["X-Is-Global"].ToString().Equals("true", StringComparison.OrdinalIgnoreCase))
            return false;
        return int.TryParse(request.Headers["X-Company-Id"].FirstOrDefault(), out int hoId) && hoId > 0 &&
               string.Equals(request.Headers["X-Access-Scope"].FirstOrDefault(), "3", StringComparison.OrdinalIgnoreCase);
    }

    public static List<int> ResolveAllowedBranchIds(this HttpRequest request)
    {
        var raw = request.Headers["X-Allowed-Branch-Ids"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(raw)) return new List<int>();
        return raw.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
            .Where(id => id > 0)
            .Distinct()
            .ToList();
    }

    public static (int BranchId, int PlantId) ResolveScope(this HttpRequest request, int queryBranchId = 0, int queryPlantId = 0)
    {
        bool isGlobal = request.Headers["X-Is-Global"].ToString().Equals("true", StringComparison.OrdinalIgnoreCase);
        bool isCompany = request.IsCompanyScoped();

        int.TryParse(request.Headers["X-Branch-Id"].FirstOrDefault(), out int headerBranchId);
        int.TryParse(request.Headers["X-Plant-Id"].FirstOrDefault(), out int headerPlantId);

        var allowedPlants = request.ResolveAllowedPlantIdsInternal();

        // Effective Branch:
        // Global Admins can query any branch explicitly or fallback to their header-selected branch.
        // Company users can switch only among branches in their authorised AllowedBranchIds.
        // Branch/Plant users are strictly pinned to their header BranchId (never trust queryBranchId).
        int effectiveBranchId;
        if (isGlobal)
        {
            effectiveBranchId = queryBranchId > 0 ? queryBranchId : headerBranchId;
        }
        else if (isCompany)
        {
            var allowedBranches = request.ResolveAllowedBranchIds();
            if (queryBranchId > 0 && allowedBranches.Contains(queryBranchId))
                effectiveBranchId = queryBranchId;
            else if (headerBranchId > 0 && (!allowedBranches.Any() || allowedBranches.Contains(headerBranchId)))
                effectiveBranchId = headerBranchId;
            else
                effectiveBranchId = allowedBranches.FirstOrDefault();
        }
        else
        {
            effectiveBranchId = headerBranchId;
        }

        // Effective Plant:
        // Global Admins can query any plant explicitly or fallback to their header-selected plant.
        // Non-global users may ONLY select a queryPlantId if it is inside their authorised AllowedPlantIds.
        int effectivePlantId;
        if (isGlobal)
        {
            effectivePlantId = queryPlantId > 0 ? queryPlantId : headerPlantId;
        }
        else if (allowedPlants != null && allowedPlants.Count > 0)
        {
            if (queryPlantId > 0 && allowedPlants.Contains(queryPlantId))
                effectivePlantId = queryPlantId;
            else if (headerPlantId > 0 && allowedPlants.Contains(headerPlantId))
                effectivePlantId = headerPlantId;
            else
                effectivePlantId = allowedPlants.First();
        }
        else
        {
            // No explicit plant allow-list header: pin strictly to header plant (never trust arbitrary queryPlantId)
            effectivePlantId = headerPlantId;
        }

        return (effectiveBranchId, effectivePlantId);
    }

    private static List<int>? ResolveAllowedPlantIdsInternal(this HttpRequest request)
    {
        var allowedPlantsHeader = request.Headers["X-Allowed-Plant-Ids"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(allowedPlantsHeader))
            return null;

        return allowedPlantsHeader.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
            .Where(id => id > 0)
            .Distinct()
            .ToList();
    }

    public static (int BranchId, int PlantId, List<int>? AllowedPlantIds) ResolveScopeWithAllowedPlants(this HttpRequest request, int queryBranchId = 0, int queryPlantId = 0)
    {
        var (branchId, plantId) = request.ResolveScope(queryBranchId, queryPlantId);
        var allowedPlantIds = request.ResolveAllowedPlantIdsInternal();
        return (branchId, plantId, allowedPlantIds);
    }

    public static int ResolveUserId(this HttpRequest request, int fallbackUserId = 1)
    {
        if (int.TryParse(request.Headers["X-User-Id"].FirstOrDefault(), out int headerUserId) && headerUserId > 0)
            return headerUserId;

        return fallbackUserId > 0 ? fallbackUserId : 1;
    }

    public static int ResolveRoleId(this HttpRequest request)
    {
        return int.TryParse(request.Headers["X-User-Role-Id"].FirstOrDefault(), out int roleId) && roleId > 0
            ? roleId
            : 0;
    }

    public static async Task<int?> ResolveOperatorFilterUserIdAsync(this HttpRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Headers["X-Is-Global"].ToString().Equals("true", StringComparison.OrdinalIgnoreCase))
            return null;

        if (!int.TryParse(request.Headers["X-User-Id"].FirstOrDefault(), out int userId) || userId <= 0)
            return null;

        int roleId = request.ResolveRoleId();
        if (roleId == 1)
            return null;

        var sender = request.HttpContext?.RequestServices.GetService<ISender>();
        if (sender != null)
        {
            return await sender.Send(new GetOperatorFilterScopeQuery(userId, roleId), cancellationToken);
        }

        var db = request.HttpContext?.RequestServices.GetService<IApplicationDbContext>()
                 ?? request.HttpContext?.RequestServices.GetService<ApplicationDbContext>();
        if (db != null)
        {
            return await new GetOperatorFilterScopeQueryHandler(db)
                .Handle(new GetOperatorFilterScopeQuery(userId, roleId), cancellationToken);
        }

        return userId;
    }
}
