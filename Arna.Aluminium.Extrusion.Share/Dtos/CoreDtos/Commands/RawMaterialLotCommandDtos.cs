namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateRawMaterialLotDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public int? GoodsReceiptItemId { get; set; }
    public int ItemId { get; set; }
    public int AlloyId { get; set; }
    public string HeatNumber { get; set; } = string.Empty;
    public string SourceType { get; set; } = "PURCHASED";
    public int? SupplierId { get; set; }
    public decimal? DiameterMm { get; set; }
    public decimal? CutLengthMm { get; set; }
    public decimal ReceivedPieces { get; set; }
    public decimal CurrentPieces { get; set; }
    public decimal ReceivedWeightKg { get; set; }
    public decimal CurrentWeightKg { get; set; }
    public int StatusId { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;
}

public class UpdateRawMaterialLotDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public int? GoodsReceiptItemId { get; set; }
    public int ItemId { get; set; }
    public int AlloyId { get; set; }
    public string HeatNumber { get; set; } = string.Empty;
    public string SourceType { get; set; } = "PURCHASED";
    public int? SupplierId { get; set; }
    public decimal? DiameterMm { get; set; }
    public decimal? CutLengthMm { get; set; }
    public decimal ReceivedPieces { get; set; }
    public decimal CurrentPieces { get; set; }
    public decimal ReceivedWeightKg { get; set; }
    public decimal CurrentWeightKg { get; set; }
    public int StatusId { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; } = 1;
}

