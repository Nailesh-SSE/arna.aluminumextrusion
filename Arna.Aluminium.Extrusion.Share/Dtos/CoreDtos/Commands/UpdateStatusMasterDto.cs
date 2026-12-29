namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UpdateStatusMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public string StatusGroup { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
