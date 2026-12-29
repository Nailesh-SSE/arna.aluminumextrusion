using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ScrapRecovery : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionRejectionId { get; set; }
    public int DestinationItemId { get; set; }
    public string RecoveryNo { get; set; } = string.Empty;
    public int? WIPBatchId { get; set; }
    public decimal RecoveryQuantity { get; set; }
    public int UomId { get; set; }
    public decimal RecoveryWeight { get; set; }
    public int WarehouseLocationId { get; set; }
    public DateTime RecoveryDateTime { get; set; }
    public int RecoveredByUserId { get; set; }
    public int StatusId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
