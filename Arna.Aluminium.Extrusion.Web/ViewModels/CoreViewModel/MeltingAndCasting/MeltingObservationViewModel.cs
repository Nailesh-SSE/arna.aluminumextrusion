namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.MeltingAndCasting;

public class MeltingObservationViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int MeltingBatchId { get; set; }
    public string ObservationCode { get; set; } = string.Empty;
    public string? ObservationValue { get; set; }
    public int? UomId { get; set; }
    public DateTime ObservedAt { get; set; }
    public int ObservedByUserId { get; set; }
    public bool IsActive { get; set; } = true;
}