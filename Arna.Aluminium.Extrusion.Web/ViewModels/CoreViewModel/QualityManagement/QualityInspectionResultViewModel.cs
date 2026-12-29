namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.QualityManagement;

public class QualityInspectionResultViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int QualityCheckId { get; set; }
    public string TestCode { get; set; } = string.Empty;
    public decimal? MeasuredValue { get; set; }
    public string? TextValue { get; set; }
    public int? UomId { get; set; }
    public decimal? LowerLimit { get; set; }
    public decimal? UpperLimit { get; set; }
    public string ResultStatus { get; set; } = string.Empty;
    public int QualityParameterId { get; set; }
    public int? QualityInspectionSampleId { get; set; }
    public int? QualityPlanCheckpointParameterId { get; set; }
    public bool IsActive { get; set; } = true;
}