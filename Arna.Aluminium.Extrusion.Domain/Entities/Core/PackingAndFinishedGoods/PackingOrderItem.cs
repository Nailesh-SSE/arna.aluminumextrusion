using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class PackingOrderItem : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int PackingOrderId { get; set; }
    public int LineNo { get; set; }
    public int ProductionBatchId { get; set; }
    public int ItemId { get; set; }
    public int PackingTypeId { get; set; }
    public decimal RequiredQuantity { get; set; }
    public int? PackingSpecificationId { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public int StatusId { get; set; }
    public string? CustomerSpecification { get; set; }
    public int QualityReleaseId { get; set; }
    public int SourceWIPBatchId { get; set; }
    public int UomId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
