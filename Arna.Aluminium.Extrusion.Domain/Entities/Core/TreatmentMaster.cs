using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class TreatmentMaster : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string TreatmentCode { get; set; } = string.Empty;
    public string TreatmentName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
