namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.HeatTreatmentAndAgeing;

public class AgeingBatchViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string Code { get; set; } = string.Empty;
    public int? FurnaceId { get; set; }
    public DateTime? ChargeDate { get; set; }
    public int? ChargeShiftId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int StatusId { get; set; }
    public int AgeingPlanId { get; set; }
    public decimal? TargetTemperature { get; set; }
    public int? TargetSoakTimeMinutes { get; set; }
    public decimal? ActualPeakTemperature { get; set; }
    public int? ActualSoakTimeMinutes { get; set; }
    public int? OperatorUserId { get; set; }
    public bool IsActive { get; set; } = true;
}