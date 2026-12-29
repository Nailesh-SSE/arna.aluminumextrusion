namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class PlantDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string? Address1 { get; set; }
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public string? City { get; set; }
    public string? Pincode { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
