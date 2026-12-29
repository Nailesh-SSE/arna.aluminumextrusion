using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class BundleItem : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int BundleId { get; set; }
    public int PieceNo { get; set; }
    public decimal? LengthMm { get; set; }
    public decimal? Weight { get; set; }
    public int? QualityStatusId { get; set; }
    public int SourceWIPBatchId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
