using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProcessMaster : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string ProcessCode { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public string ProcessCategory { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsQualityRelevant { get; set; } = false;
    public bool IsWipStage { get; set; } = true;
}
