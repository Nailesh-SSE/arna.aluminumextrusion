namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateWarehouseLocationDto
{
    public int WarehouseId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public string? LocationName { get; set; }
    public string? LocationType { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}
