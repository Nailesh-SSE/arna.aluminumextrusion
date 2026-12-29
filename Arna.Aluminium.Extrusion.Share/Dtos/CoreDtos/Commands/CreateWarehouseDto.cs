namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateWarehouseDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string WarehouseType { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public List<CreateWarehouseLocationDto> Locations { get; set; } = new();
}
