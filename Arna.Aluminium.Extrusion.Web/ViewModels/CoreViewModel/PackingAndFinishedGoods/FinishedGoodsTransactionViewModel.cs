namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.PackingAndFinishedGoods;

public class FinishedGoodsTransactionViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int BundleId { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public int? FromLocationId { get; set; }
    public int? ToLocationId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public DateTime TransactionDate { get; set; }
    public int PerformedByUserId { get; set; }
    public int WarehouseId { get; set; }
    public int? FinishedGoodsReceiptItemId { get; set; }
    public int? ReversalOfTransactionId { get; set; }
    public Guid RequestKey { get; set; }
    public bool IsActive { get; set; } = true;
}