namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class CreateConfigurationDto
{
    public string Configkey { get; set; } = string.Empty;
    public string ConfigName { get; set; } = string.Empty;
    public string ConfigValue { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? BranchId { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}
