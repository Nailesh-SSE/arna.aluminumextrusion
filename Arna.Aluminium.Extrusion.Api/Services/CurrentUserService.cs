using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Arna.Aluminium.Extrusion.Api.Services;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int UserId
    {
        get
        {
            var raw = _httpContextAccessor.HttpContext?.Request.Headers["X-User-Id"].FirstOrDefault();
            return int.TryParse(raw, out var id) && id > 0 ? id : 0;
        }
    }

    public int CompanyId
    {
        get
        {
            var raw = _httpContextAccessor.HttpContext?.Request.Headers["X-Company-Id"].FirstOrDefault();
            return int.TryParse(raw, out var id) && id > 0 ? id : 0;
        }
    }

    public int BranchId
    {
        get
        {
            var raw = _httpContextAccessor.HttpContext?.Request.Headers["X-Branch-Id"].FirstOrDefault();
            return int.TryParse(raw, out var id) && id > 0 ? id : 0;
        }
    }

    public int PlantId
    {
        get
        {
            var raw = _httpContextAccessor.HttpContext?.Request.Headers["X-Plant-Id"].FirstOrDefault();
            return int.TryParse(raw, out var id) && id > 0 ? id : 0;
        }
    }

    public int RoleId
    {
        get
        {
            var raw = _httpContextAccessor.HttpContext?.Request.Headers["X-User-Role-Id"].FirstOrDefault();
            return int.TryParse(raw, out var id) && id > 0 ? id : 0;
        }
    }

    public bool IsGlobal =>
        _httpContextAccessor.HttpContext?.Request.Headers["X-Is-Global"].ToString()
            .Equals("true", StringComparison.OrdinalIgnoreCase) ?? false;

    public bool IsCompanyScoped =>
        !IsGlobal &&
        CompanyId > 0 &&
        string.Equals(
            _httpContextAccessor.HttpContext?.Request.Headers["X-Access-Scope"].FirstOrDefault(),
            "3",
            StringComparison.OrdinalIgnoreCase);

    public IReadOnlyList<int> AllowedBranchIds
    {
        get
        {
            var raw = _httpContextAccessor.HttpContext?.Request.Headers["X-Allowed-Branch-Ids"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return Array.Empty<int>();
            }

            return raw.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
                .Where(id => id > 0)
                .ToArray();
        }
    }

    public IReadOnlyList<int> AllowedPlantIds
    {
        get
        {
            var raw = _httpContextAccessor.HttpContext?.Request.Headers["X-Allowed-Plant-Ids"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return Array.Empty<int>();
            }

            return raw.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
                .Where(id => id > 0)
                .ToArray();
        }
    }
}
