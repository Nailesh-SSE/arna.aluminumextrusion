namespace Arna.Aluminium.Extrusion.Application.Common.Interfaces;

/// <summary>
/// Cached lookup service for StatusMaster IDs and StatusCodes, scoped by BranchId with fallback to BranchId = 1.
/// </summary>
public interface IStatusLookupService
{
    Task<int?> GetStatusIdAsync(int branchId, string statusGroup, string statusCode, CancellationToken cancellationToken = default);
    Task<int> GetRequiredStatusIdAsync(int branchId, string statusGroup, string statusCode, CancellationToken cancellationToken = default);
    Task<string?> GetStatusCodeAsync(int statusId, CancellationToken cancellationToken = default);
    void InvalidateCache();
}
