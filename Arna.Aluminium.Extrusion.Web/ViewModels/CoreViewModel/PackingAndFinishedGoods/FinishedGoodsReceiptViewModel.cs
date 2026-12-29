namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.PackingAndFinishedGoods;

public class FinishedGoodsReceiptViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string ReceiptNo { get; set; } = string.Empty;
    public int ProductionOrderId { get; set; }
    public int WarehouseLocationId { get; set; }
    public DateTime? ReceiptDateTime { get; set; }
    public int StatusId { get; set; }
    public int? ReceiptByUserId { get; set; }
    public int WarehouseId { get; set; }
    public bool IsActive { get; set; } = true;
}