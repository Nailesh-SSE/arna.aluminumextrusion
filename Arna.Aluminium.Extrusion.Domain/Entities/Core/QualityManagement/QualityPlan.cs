using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class QualityPlan : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string QualityPlanCode { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public int? CustomerId { get; set; }
    public int VersionNo { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public int StatusId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
