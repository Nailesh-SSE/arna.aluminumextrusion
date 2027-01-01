using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Arna.Aluminium.Extrusion.Infrastructure.Services;

public sealed class StatusLookupService : IStatusLookupService
{
    private const string CacheVersionKey = "StatusLookupService_Version";
    private readonly IApplicationDbContext _context;
    private readonly IMemoryCache _cache;

    public StatusLookupService(IApplicationDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<int?> GetStatusIdAsync(int branchId, string statusGroup, string statusCode, CancellationToken cancellationToken = default)
    {
        var version = GetOrCreateVersion();
        var cacheKey = $"StatusId:{version}:{branchId}:{statusGroup.ToUpperInvariant()}:{statusCode.ToUpperInvariant()}";

        if (_cache.TryGetValue(cacheKey, out int? cachedId))
        {
            return cachedId;
        }

        var normalizedGroup = statusGroup.Trim().ToUpperInvariant();
        var normalizedCode = statusCode.Trim().ToUpperInvariant();

        var matches = await _context.StatusMaster.AsNoTracking()
            .Where(s => !s.IsDelete
                        && s.IsActive
                        && s.StatusGroup == normalizedGroup
                        && s.StatusCode == normalizedCode
                        && (s.BranchId == branchId || s.BranchId == null || s.BranchId == 1))
            .Select(s => new { s.Id, s.BranchId })
            .ToListAsync(cancellationToken);

        var resolvedId = matches.FirstOrDefault(s => s.BranchId == branchId)?.Id
                      ?? matches.FirstOrDefault(s => s.BranchId == null)?.Id
                      ?? matches.FirstOrDefault(s => s.BranchId == 1)?.Id;

        if (resolvedId.HasValue)
        {
            _cache.Set(cacheKey, resolvedId, TimeSpan.FromMinutes(30));
        }

        return resolvedId;
    }

    public async Task<int> GetRequiredStatusIdAsync(int branchId, string statusGroup, string statusCode, CancellationToken cancellationToken = default)
    {
        var id = await GetStatusIdAsync(branchId, statusGroup, statusCode, cancellationToken);
        if (!id.HasValue || id.Value <= 0)
        {
            throw new InvalidOperationException(
                $"Required status '{statusGroup}/{statusCode}' is missing from StatusMaster for BranchId={branchId} (or global default). Run database seeding.");
        }

        return id.Value;
    }

    public async Task<string?> GetStatusCodeAsync(int statusId, CancellationToken cancellationToken = default)
    {
        if (statusId <= 0)
        {
            return null;
        }

        var version = GetOrCreateVersion();
        var cacheKey = $"StatusCode:{version}:{statusId}";

        if (_cache.TryGetValue(cacheKey, out string? cachedCode))
        {
            return cachedCode;
        }

        var code = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == statusId && !s.IsDelete)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(code))
        {
            _cache.Set(cacheKey, code, TimeSpan.FromMinutes(30));
        }

        return code;
    }

    public void InvalidateCache()
    {
        var nextVersion = GetOrCreateVersion() + 1;
        _cache.Set(CacheVersionKey, nextVersion, TimeSpan.FromDays(1));
    }

    private long GetOrCreateVersion()
    {
        if (_cache.TryGetValue(CacheVersionKey, out long version))
        {
            return version;
        }

        _cache.Set(CacheVersionKey, 1L, TimeSpan.FromDays(1));
        return 1L;
    }
}
