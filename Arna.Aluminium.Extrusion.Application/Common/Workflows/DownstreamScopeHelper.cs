using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Common.Workflows;

/// <summary>
/// Shared helper for Modules 8–13: resolves owning active CompanyId, verifies active plant-branch-HO scope,
/// resolves StatusMaster IDs strictly read-only, executes transactions with SQL retry strategy support,
/// and generates scoped document numbers.
/// </summary>
internal static class DownstreamScopeHelper
{
    public static async Task<(bool Ok, int CompanyId, string Error)> ResolveAndValidateScopeAsync(
        IApplicationDbContext context,
        int branchId,
        int plantId,
        CancellationToken ct)
    {
        if (branchId <= 0 || plantId <= 0)
            return (false, 0, "Valid BranchId and PlantId are required.");

        var branch = await context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == branchId && !c.IsDelete, ct);
        if (branch == null)
            return (false, 0, "Branch not found.");
        if (!branch.IsActive)
            return (false, 0, "Branch is inactive.");

        if (!branch.CompanyId.HasValue || branch.CompanyId.Value <= 0)
            return (false, 0, "Branch is not linked to an active Company.");

        var hoExists = await context.Company.AsNoTracking()
            .AnyAsync(h => h.Id == branch.CompanyId.Value && h.IsActive && !h.IsDelete, ct);
        if (!hoExists)
            return (false, 0, "Owning Company is inactive or not found.");

        var plant = await context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == plantId && p.BranchId == branchId && !p.IsDelete, ct);
        if (plant == null)
            return (false, 0, "Plant does not belong to the specified branch.");
        if (!plant.IsActive)
            return (false, 0, "Plant is inactive.");

        return (true, branch.CompanyId.Value, string.Empty);
    }

    /// <summary>
    /// Strictly read-only StatusMaster lookup (no hidden writes or CreatedBy=1 mutations during command prep).
    /// Returns 0 if the requested status is not configured.
    /// </summary>
    public static async Task<int> ResolveStatusIdAsync(
        IApplicationDbContext context,
        int branchId,
        string group,
        string code,
        CancellationToken ct)
    {
        return await context.StatusMaster.AsNoTracking()
            .Where(s => !s.IsDelete && s.IsActive && s.StatusGroup == group && s.StatusCode == code &&
                        (s.BranchId == branchId || s.BranchId == 1))
            .OrderByDescending(s => s.BranchId == branchId)
            .Select(s => s.Id)
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>
    /// Runs an atomic unit of work inside EF Core's configured execution strategy so SQL Server
    /// EnableRetryOnFailure works cleanly with explicit transactions (and no-ops transactions on InMemory).
    /// </summary>
    public static async Task<T> ExecuteInTransactionAsync<T>(
        IApplicationDbContext context,
        Func<Task<T>> operation,
        CancellationToken ct)
    {
        if (context.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory")
            return await operation();

        var strategy = context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await context.Database.BeginTransactionAsync(ct);
            var result = await operation();
            await tx.CommitAsync(ct);
            return result;
        });
    }

    public static string GenerateDocNo(string prefix, int plantId)
        => $"{prefix}-P{plantId}-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}";
}
