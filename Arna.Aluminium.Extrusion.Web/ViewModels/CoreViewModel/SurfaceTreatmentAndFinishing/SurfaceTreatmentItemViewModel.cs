namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.SurfaceTreatmentAndFinishing;

public class SurfaceTreatmentItemViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int SurfaceTreatmentOrderId { get; set; }
    public int ProductionBatchId { get; set; }
    public decimal InputQuantity { get; set; }
    public decimal InputWeight { get; set; }
    public string? RequiredColourCode { get; set; }
    public decimal? OutputQuantity { get; set; }
    public decimal? OutputWeight { get; set; }
    public int SourceWIPBatchId { get; set; }
    public int UomId { get; set; }
    public int? OutputWIPBatchId { get; set; }
    public int? ProductionRejectionId { get; set; }
    public decimal? CoatingWeight { get; set; }
    public bool IsActive { get; set; } = true;
}