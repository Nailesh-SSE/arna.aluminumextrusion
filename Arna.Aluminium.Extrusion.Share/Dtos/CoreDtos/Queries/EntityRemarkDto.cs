namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class EntityRemarkDto
{
    public int Id { get; set; }
    public string RemarkText { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int? PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string? EntityReferenceNo { get; set; }
    public string? ModuleDisplayName { get; set; }
    public string? ViewUrl { get; set; }
    public bool IsEntityDeleted { get; set; }
    public string RemarkType { get; set; } = "GENERAL";
    public DateTime CreatedOn { get; set; }
}
