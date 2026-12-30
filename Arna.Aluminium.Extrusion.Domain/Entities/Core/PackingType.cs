using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class PackingType : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string PackingTypeCode { get; set; } = string.Empty;
    public string PackingTypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
