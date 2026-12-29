namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateAlloyDto
{
    public int BranchId { get; set; }
    public string AlloyCode { get; set; } = string.Empty;
    public string AlloyName { get; set; } = string.Empty;
    public string? StandardName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateAlloyDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string AlloyCode { get; set; } = string.Empty;
    public string AlloyName { get; set; } = string.Empty;
    public string? StandardName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
