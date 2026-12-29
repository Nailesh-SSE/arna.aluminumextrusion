namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.PackingAndFinishedGoods;

public class BundleTareWeightViewModel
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