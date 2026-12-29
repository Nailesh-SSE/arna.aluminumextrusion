namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateTemperDto
{
    public int BranchId { get; set; }
    public string TemperCode { get; set; } = string.Empty;
    public string TemperName { get; set; } = string.Empty;
    public string? TemperType { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateTemperDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string TemperCode { get; set; } = string.Empty;
    public string TemperName { get; set; } = string.Empty;
    public string? TemperType { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
