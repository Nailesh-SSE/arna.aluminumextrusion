using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class FinishMaster : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string FinishCode { get; set; } = string.Empty;
    public string FinishName { get; set; } = string.Empty;
    public string FinishCategory { get; set; } = string.Empty;
    public string? Description { get; set; }
}
