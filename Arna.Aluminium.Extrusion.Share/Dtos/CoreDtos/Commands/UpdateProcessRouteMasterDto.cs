namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UpdateProcessRouteMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string RouteCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public int VersionNo { get; set; } = 1;
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public int StatusId { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public List<UpdateProcessRouteStepDto> Steps { get; set; } = new();
}
