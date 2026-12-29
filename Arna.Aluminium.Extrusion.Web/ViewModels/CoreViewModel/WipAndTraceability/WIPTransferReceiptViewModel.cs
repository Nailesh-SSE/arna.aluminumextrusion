namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.WipAndTraceability;

public class WIPTransferReceiptViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string ReceiptNo { get; set; } = string.Empty;
    public int WIPTransferId { get; set; }
    public int DestinationWIPBatchId { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public int UomId { get; set; }
    public decimal ReceivedWeight { get; set; }
    public int ReceivedByUserId { get; set; }
    public DateTime ReceivedDateTime { get; set; }
    public int? ReasonCodeId { get; set; }
    public Guid RequestKey { get; set; }
    public int? ReversalOfReceiptId { get; set; }
    public bool IsActive { get; set; } = true;
}