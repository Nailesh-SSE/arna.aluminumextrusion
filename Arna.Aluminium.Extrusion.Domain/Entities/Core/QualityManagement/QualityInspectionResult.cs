using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class QualityInspectionResult : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int QualityCheckId { get; set; }
    public string TestCode { get; set; } = string.Empty;
    public decimal? MeasuredValue { get; set; }
    public string? TextValue { get; set; }
    public int? UomId { get; set; }
    public decimal? LowerLimit { get; set; }
    public decimal? UpperLimit { get; set; }
    public string ResultStatus { get; set; } = string.Empty;
    public int QualityParameterId { get; set; }
    public int? QualityInspectionSampleId { get; set; }
    public int? QualityPlanCheckpointParameterId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
