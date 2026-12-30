using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class RawMaterialLot : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public int? GoodsReceiptItemId { get; set; }
    public int ItemId { get; set; }
    public int AlloyId { get; set; }
    public string HeatNumber { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty; // PURCHASED / INTERNAL_CAST
    public int? SupplierId { get; set; }
    public decimal? DiameterMm { get; set; }
    public decimal? CutLengthMm { get; set; }
    public decimal ReceivedPieces { get; set; }
    public decimal CurrentPieces { get; set; }
    public decimal ReceivedWeightKg { get; set; }
    public decimal CurrentWeightKg { get; set; }
    public int StatusId { get; set; }
    public string? Remarks { get; set; }

    [Timestamp]
    public byte[]? RowVersion { get; set; }
}

