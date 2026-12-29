namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.PackingAndFinishedGoods;

public class BundleViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string BundleNo { get; set; } = string.Empty;
    public int PackingOrderId { get; set; }
    public int? SalesOrderItemId { get; set; }
    public int ProductionBatchId { get; set; }
    public int ItemId { get; set; }
    public int? PackingSpecificationId { get; set; }
    public int? ProfileId { get; set; }
    public int? CustomerId { get; set; }
    public int PackingTypeId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal NetWeight { get; set; }
    public decimal GrossWeight { get; set; }
    public int StatusId { get; set; }
    public int? BarcodeId { get; set; }
    public int? PackedByUserId { get; set; }
    public DateTime? PackedOn { get; set; }
    public int PackingOrderItemId { get; set; }
    public bool IsActive { get; set; } = true;
}