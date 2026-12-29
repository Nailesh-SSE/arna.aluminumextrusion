using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class TemperDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string TemperCode { get; set; } = string.Empty;
    public string TemperName { get; set; } = string.Empty;
    public string? TemperType { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
