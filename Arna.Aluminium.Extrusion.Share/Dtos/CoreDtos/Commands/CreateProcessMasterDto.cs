namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateProcessMasterDto
{
    public int BranchId { get; set; }
    public string ProcessCode { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public string ProcessCategory { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsQualityRelevant { get; set; }
    public bool IsWipStage { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}
