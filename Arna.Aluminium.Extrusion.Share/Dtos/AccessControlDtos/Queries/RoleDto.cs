namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class RoleDto
{
    public int Id { get; set; }
    public int? CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public int? BranchId { get; set; }
    public string? BranchName { get; set; }
    public int? PlantId { get; set; }
    public string? PlantName { get; set; }
    public bool IsGlobalRole => (!CompanyId.HasValue || CompanyId.Value <= 0)
                             && (!BranchId.HasValue || BranchId.Value <= 0)
                             && (!PlantId.HasValue || PlantId.Value <= 0);
    public bool IsCompanyRole => CompanyId.HasValue && CompanyId.Value > 0
                              && (!BranchId.HasValue || BranchId.Value <= 0)
                              && (!PlantId.HasValue || PlantId.Value <= 0);
    public bool IsPlantRole => PlantId.HasValue && PlantId.Value > 0;
    public string RoleName { get; set; } = string.Empty;
    public int RoleLevel { get; set; }
    public bool IsActive { get; set; } = true;
}
