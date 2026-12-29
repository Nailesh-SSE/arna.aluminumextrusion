namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.WipAndTraceability;

public class WIPTransactionViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int WIPBatchId { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public int? FromProcessId { get; set; }
    public int? ToProcessId { get; set; }
    public int? FromLocationId { get; set; }
    public int? ToLocationId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public DateTime TransactionDate { get; set; }
    public int PerformedByUserId { get; set; }
    public int? ReasonCodeId { get; set; }
    public string? ReferenceNo { get; set; }
    public string TransactionNo { get; set; } = string.Empty;
    public int? RelatedWIPBatchId { get; set; }
    public string Direction { get; set; } = string.Empty;
    public Guid EventKey { get; set; }
    public int LegNo { get; set; }
    public int? ProductionOperationId { get; set; }
    public int? ProductionOutputId { get; set; }
    public int? ProductionRejectionId { get; set; }
    public int? WIPTransferId { get; set; }
    public int? WIPTransferReceiptId { get; set; }
    public int? ReversalOfTransactionId { get; set; }
    public bool IsActive { get; set; } = true;
}