using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class Category : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string? CategoryImage { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int? ParentId { get; set; }
}
