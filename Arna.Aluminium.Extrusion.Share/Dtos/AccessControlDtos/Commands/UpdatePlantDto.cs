namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UpdatePlantDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string? Address1 { get; set; }
    public int? StateId { get; set; }
    public string? City { get; set; }
    public string? Pincode { get; set; }
    public bool IsActive { get; set; } = true;
    public int? UpdatedBy { get; set; }
}
