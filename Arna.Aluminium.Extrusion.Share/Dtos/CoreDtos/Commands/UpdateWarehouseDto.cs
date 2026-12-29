namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UpdateWarehouseDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string WarehouseType { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public List<UpdateWarehouseLocationDto> Locations { get; set; } = new();
}
