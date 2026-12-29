namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.MeltingAndCasting;

public class MeltingOutputViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int MeltingBatchId { get; set; }
    public string OutputType { get; set; } = string.Empty;
    public int? CastingBatchId { get; set; }
    public int? ItemId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public DateTime OutputDateTime { get; set; }
    public int? ReasonCodeId { get; set; }
    public bool IsActive { get; set; } = true;
}