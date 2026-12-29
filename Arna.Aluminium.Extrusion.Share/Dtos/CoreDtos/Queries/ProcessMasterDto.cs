namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ProcessMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string ProcessCode { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public string ProcessCategory { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsQualityRelevant { get; set; }
    public bool IsWipStage { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
