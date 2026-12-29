namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateCategoryDto
{
    public int BranchId { get; set; }
    public string? CategoryImage { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateCategoryDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string? CategoryImage { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
