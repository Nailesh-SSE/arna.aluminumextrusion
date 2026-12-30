using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class Alloy : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string AlloyCode { get; set; } = string.Empty;
    public string AlloyName { get; set; } = string.Empty;
    public string? StandardName { get; set; }
    public string? Description { get; set; }
}
