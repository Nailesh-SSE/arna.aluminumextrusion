namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UpdateMachineTypeDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string MachineTypeCode { get; set; } = string.Empty;
    public string MachineTypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
