namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UpdateMachineProcessMappingDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int MachineId { get; set; }
    public int ProcessId { get; set; }
    public bool IsDefaultProcess { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
