namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class FinishedGoodsReceiptItemRecordDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int FinishedGoodsReceiptId { get; set; }
    public int BundleId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public int QualityReleaseId { get; set; }
    public bool IsActive { get; set; } = true;
}