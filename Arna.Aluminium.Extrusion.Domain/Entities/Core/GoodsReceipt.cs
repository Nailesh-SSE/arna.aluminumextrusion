using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class GoodsReceipt : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string GoodsReceiptNo { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public DateTime ReceiptDateTime { get; set; } = DateTime.UtcNow;
    public string? PackingSlipNo { get; set; }
    public string? VehicleNumber { get; set; }
    public int StatusId { get; set; }
    public int? ReceivedByUserId { get; set; }
    public string? Remarks { get; set; }
}

