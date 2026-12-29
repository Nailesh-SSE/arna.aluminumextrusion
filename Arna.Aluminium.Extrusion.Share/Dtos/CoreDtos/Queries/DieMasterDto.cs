using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class DieMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public string DieCode { get; set; } = string.Empty;
    public string DieName { get; set; } = string.Empty;
    public int ProfileId { get; set; }
    public string ProfileCode { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public string? DieType { get; set; }
    public int CavityCount { get; set; }
    public bool IsCustomDie { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public int? LocationId { get; set; }
    public string? LocationName { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public bool IsQaVerified { get; set; }
    public string? BreakdownReason { get; set; }
    public int? BOMId { get; set; }
    public string? BOMCode { get; set; }
    public string? BOMStatusName { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
