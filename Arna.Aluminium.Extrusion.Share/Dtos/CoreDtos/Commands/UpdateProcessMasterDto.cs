namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UpdateProcessMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string ProcessCode { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public string ProcessCategory { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsQualityRelevant { get; set; }
    public bool IsWipStage { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
