namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateEntityRemarkDto
{
    public string RemarkText { get; set; } = string.Empty;
    public int UserId { get; set; }
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int? PlantId { get; set; }
    public string ModuleName { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string? EntityReferenceNo { get; set; }
    public string RemarkType { get; set; } = "GENERAL";
}
