using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class BundleTareWeight : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int BundleId { get; set; }
    public int? PackingMaterialId { get; set; }
    public decimal Weight { get; set; }
    public int UomId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
