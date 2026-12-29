using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Models;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public int TotalPages => PageSize > 0 ? Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize)) : 1;
}

public record PagedQueryRequest(
    int PageNumber = 1,
    int PageSize = 50,
    string? SearchTerm = null,
    string? SortBy = null,
    bool SortDescending = false)
{
    public int NormalizedPageNumber => PageNumber < 1 ? 1 : PageNumber;
    public int NormalizedPageSize => PageSize <= 0 ? 50 : (PageSize > 200 ? 200 : PageSize);
}
