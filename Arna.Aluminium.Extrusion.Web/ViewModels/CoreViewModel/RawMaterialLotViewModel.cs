using System;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel;

public class RawMaterialLotViewModel
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string LotNumber { get; set; } = string.Empty;
    public int? GoodsReceiptItemId { get; set; }
    public int? QualityCheckId { get; set; }
    public string? CheckNo { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int AlloyId { get; set; }
    public string AlloyCode { get; set; } = string.Empty;
    public string HeatNumber { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public decimal? DiameterMm { get; set; }
    public decimal? CutLengthMm { get; set; }
    public decimal ReceivedPieces { get; set; }
    public decimal CurrentPieces { get; set; }
    public decimal ReceivedWeightKg { get; set; }
    public decimal CurrentWeightKg { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}

