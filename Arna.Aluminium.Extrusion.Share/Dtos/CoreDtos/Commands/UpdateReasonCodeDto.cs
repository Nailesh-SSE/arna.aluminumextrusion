namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UpdateReasonCodeDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int? PlantId { get; set; }
    public string ReasonType { get; set; } = string.Empty;
    public string ReasonCode { get; set; } = string.Empty;
    public string ReasonName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
