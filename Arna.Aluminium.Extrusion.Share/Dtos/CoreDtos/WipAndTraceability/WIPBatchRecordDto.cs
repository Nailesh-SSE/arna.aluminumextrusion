namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class WIPBatchRecordDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionBatchId { get; set; }
    public int ProcessId { get; set; }
    public int? WarehouseLocationId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public int? BarcodeId { get; set; }
    public int StatusId { get; set; }
    public string WIPBatchNo { get; set; } = string.Empty;
    public int? ProductionOutputId { get; set; }
    public int ProductionOperationId { get; set; }
    public DateTime ReceivedDateTime { get; set; }
    public DateTime? ClosedDateTime { get; set; }
    public byte[]? RowVersion { get; set; }
    public bool IsActive { get; set; } = true;
}