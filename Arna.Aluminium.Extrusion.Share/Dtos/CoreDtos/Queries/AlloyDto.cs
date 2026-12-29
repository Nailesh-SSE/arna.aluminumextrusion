using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class AlloyDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string AlloyCode { get; set; } = string.Empty;
    public string AlloyName { get; set; } = string.Empty;
    public string? StandardName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
