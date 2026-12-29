namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.HeatTreatmentAndAgeing;

public class AgeingPlanItemViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int AgeingPlanId { get; set; }
    public int ProductionBatchId { get; set; }
    public int? TemperId { get; set; }
    public int SourceWIPBatchId { get; set; }
    public decimal PlannedQuantity { get; set; }
    public int UomId { get; set; }
    public decimal PlannedWeight { get; set; }
    public bool IsActive { get; set; } = true;
}