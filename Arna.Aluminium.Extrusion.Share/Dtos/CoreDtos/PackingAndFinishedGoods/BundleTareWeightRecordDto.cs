namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class BundleTareWeightRecordDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int BundleId { get; set; }
    public int? PackingMaterialId { get; set; }
    public decimal Weight { get; set; }
    public int UomId { get; set; }
    public bool IsActive { get; set; } = true;
}