using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class MachineType : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string MachineTypeCode { get; set; } = string.Empty;
    public string MachineTypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
