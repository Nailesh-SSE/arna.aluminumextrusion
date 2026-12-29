namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class SurfaceVendorMovementRecordDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int SurfaceTreatmentItemId { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public int? DispatchId { get; set; }
    public string DocumentNo { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public DateTime MovementDateTime { get; set; }
    public int PerformedByUserId { get; set; }
    public Guid RequestKey { get; set; }
    public bool IsActive { get; set; } = true;
}