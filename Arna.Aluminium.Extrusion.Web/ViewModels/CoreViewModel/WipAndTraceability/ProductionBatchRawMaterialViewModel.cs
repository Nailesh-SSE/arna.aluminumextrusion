namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.WipAndTraceability;

public class ProductionBatchRawMaterialViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionBatchId { get; set; }
    public int RawMaterialLotId { get; set; }
    public int? BilletHeatingChargeItemId { get; set; }
    public int MaterialIssueItemId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public int ExtrusionRunItemId { get; set; }
    public DateTime ConsumptionDateTime { get; set; }
    public bool IsActive { get; set; } = true;
}