using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class QualityPlanCheckpointParameter : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int QualityPlanCheckpointId { get; set; }
    public int QualityParameterId { get; set; }
    public int SequenceNo { get; set; }
    public decimal? LowerLimit { get; set; }
    public decimal? UpperLimit { get; set; }
    public decimal? TargetValue { get; set; }
    public string? SpecificationText { get; set; }
    public decimal? SamplingQuantity { get; set; }
    public int? SamplingUomId { get; set; }
    public bool IsMandatory { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
