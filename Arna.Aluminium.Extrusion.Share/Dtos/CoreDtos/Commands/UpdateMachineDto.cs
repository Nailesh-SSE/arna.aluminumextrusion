namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UpdateMachineDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int MachineTypeId { get; set; }
    public string MachineCode { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int StatusId { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
