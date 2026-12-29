using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class FinishedGoodsReceipt : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string ReceiptNo { get; set; } = string.Empty;
    public int ProductionOrderId { get; set; }
    public int WarehouseLocationId { get; set; }
    public DateTime? ReceiptDateTime { get; set; }
    public int StatusId { get; set; }
    public int? ReceiptByUserId { get; set; }
    public int WarehouseId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
