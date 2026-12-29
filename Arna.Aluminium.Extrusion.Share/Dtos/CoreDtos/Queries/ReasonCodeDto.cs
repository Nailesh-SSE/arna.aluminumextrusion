namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ReasonCodeDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int? PlantId { get; set; }
    public string? PlantName { get; set; }
    public string ReasonType { get; set; } = string.Empty;
    public string ReasonCode { get; set; } = string.Empty;
    public string ReasonName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
