using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class QualityPlanCheckpoint : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int QualityPlanId { get; set; }
    public int SequenceNo { get; set; }
    public int ProcessId { get; set; }
    public string CheckpointCode { get; set; } = string.Empty;
    public string CheckpointName { get; set; } = string.Empty;
    public string InspectionType { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
    public string? SamplingMethod { get; set; }
    public string? Description { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
