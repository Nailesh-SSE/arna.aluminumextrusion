namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreatePackingTypeDto
{
    public int BranchId { get; set; }
    public string PackingTypeCode { get; set; } = string.Empty;
    public string PackingTypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdatePackingTypeDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string PackingTypeCode { get; set; } = string.Empty;
    public string PackingTypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
