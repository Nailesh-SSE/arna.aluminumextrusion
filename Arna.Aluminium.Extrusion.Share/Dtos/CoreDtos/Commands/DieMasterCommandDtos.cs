namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateDieMasterDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string DieCode { get; set; } = string.Empty;
    public string DieName { get; set; } = string.Empty;
    public int ProfileId { get; set; }
    public string? DieType { get; set; }
    public int CavityCount { get; set; } = 1;
    public bool IsCustomDie { get; set; } = false;
    public int StatusId { get; set; }
    public int? LocationId { get; set; }
    public int? SupplierId { get; set; }
    public bool IsQaVerified { get; set; } = false;
    public string? BreakdownReason { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateDieMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string DieCode { get; set; } = string.Empty;
    public string DieName { get; set; } = string.Empty;
    public int ProfileId { get; set; }
    public string? DieType { get; set; }
    public int CavityCount { get; set; } = 1;
    public bool IsCustomDie { get; set; } = false;
    public int StatusId { get; set; }
    public int? LocationId { get; set; }
    public int? SupplierId { get; set; }
    public bool IsQaVerified { get; set; } = false;
    public string? BreakdownReason { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
