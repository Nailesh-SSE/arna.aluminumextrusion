namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.HeatTreatmentAndAgeing;

public class AgeingTemperatureLogViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int AgeingBatchId { get; set; }
    public DateTime RecordedAt { get; set; }
    public int? ZoneNo { get; set; }
    public decimal Temperature { get; set; }
    public decimal? TargetTemperature { get; set; }
    public int? RecordedByUserId { get; set; }
    public bool IsActive { get; set; } = true;
}