using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class QualityInspectionSample : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int QualityCheckId { get; set; }
    public string SampleNo { get; set; } = string.Empty;
    public string? SampleIdentifier { get; set; }
    public decimal? Quantity { get; set; }
    public int? UomId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
