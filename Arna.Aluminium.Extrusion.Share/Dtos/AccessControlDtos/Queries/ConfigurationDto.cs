namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class ConfigurationDto
{
    public int Id { get; set; }
    public string? Configkey { get; set; }
    public string? ConfigName { get; set; }
    public string? ConfigValue { get; set; }
    public string? Description { get; set; }
    public int? BranchId { get; set; }
    public string? BranchName { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
