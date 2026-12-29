namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.QualityManagement;

public class QualityInspectionSampleViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int QualityCheckId { get; set; }
    public string SampleNo { get; set; } = string.Empty;
    public string? SampleIdentifier { get; set; }
    public decimal? Quantity { get; set; }
    public int? UomId { get; set; }
    public bool IsActive { get; set; } = true;
}