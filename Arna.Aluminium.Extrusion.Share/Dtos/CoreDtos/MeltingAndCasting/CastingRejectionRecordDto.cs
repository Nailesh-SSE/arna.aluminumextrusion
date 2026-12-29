namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CastingRejectionRecordDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int CastingBatchId { get; set; }
    public int ReasonCodeId { get; set; }
    public decimal RejectionWeight { get; set; }
    public DateTime RejectionDate { get; set; }
    public bool IsActive { get; set; } = true;
}