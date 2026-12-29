namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.HeatTreatmentAndAgeing;

public class AgeingPlanViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string PlanNo { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public int? TemperId { get; set; }
    public int? MachineProcessMappingId { get; set; }
    public decimal? TargetTemperature { get; set; }
    public int? SoakTimeMinutes { get; set; }
    public DateOnly PlanDate { get; set; }
    public int StatusId { get; set; }
    public string AgeingType { get; set; } = string.Empty;
    public decimal? RampRate { get; set; }
    public string? CoolingMethod { get; set; }
    public bool IsActive { get; set; } = true;
}