namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class WipBatchDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string WIPBatchNo { get; set; } = string.Empty;
    public int ProductionBatchId { get; set; }
    public string ProductionBatchNo { get; set; } = string.Empty;
    public int ProductionOperationId { get; set; }
    public int ProcessId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public int? WarehouseLocationId { get; set; }
    public int? ProductionOutputId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public DateTime ReceivedDateTime { get; set; }
    public DateTime? ClosedDateTime { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class WipTransferDto
{
    public int Id { get; set; }
    public string TransferNo { get; set; } = string.Empty;
    public int SourceWIPBatchId { get; set; }
    public int FromProductionOperationId { get; set; }
    public int ToProductionOperationId { get; set; }
    public int? FromLocationId { get; set; }
    public int? ToLocationId { get; set; }
    public decimal TransferQuantity { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal OutstandingQuantity => TransferQuantity - ReceivedQuantity;
    public decimal TransferWeight { get; set; }
    public int UomId { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public DateTime? TransferDateTime { get; set; }
    public int? TransferredByUserId { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class WipTransactionDto
{
    public int Id { get; set; }
    public string TransactionNo { get; set; } = string.Empty;
    public int WIPBatchId { get; set; }
    public int? RelatedWIPBatchId { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Weight { get; set; }
    public int UomId { get; set; }
    public DateTime TransactionDate { get; set; }
    public int PerformedByUserId { get; set; }
    public Guid EventKey { get; set; }
    public int LegNo { get; set; }
    public string? ReferenceNo { get; set; }
}

public class CreateWipFromOutputDto
{
    public int ProductionOutputId { get; set; }
    public int? WarehouseLocationId { get; set; }
    public Guid RequestKey { get; set; } = Guid.NewGuid();
}

public class CreateWipTransferDto
{
    public int SourceWIPBatchId { get; set; }
    public int ToProductionOperationId { get; set; }
    public int? FromLocationId { get; set; }
    public int? ToLocationId { get; set; }
    public decimal TransferQuantity { get; set; }
    public decimal TransferWeight { get; set; }
    public int? ReasonCodeId { get; set; }
    public Guid RequestKey { get; set; } = Guid.NewGuid();
}

public class ReceiveWipTransferDto
{
    public int WIPTransferId { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal ReceivedWeight { get; set; }
    public int? ToLocationId { get; set; }
    public int? ReasonCodeId { get; set; }
    public Guid RequestKey { get; set; } = Guid.NewGuid();
}

public class SplitWipBatchDto
{
    public int SourceWIPBatchId { get; set; }
    public List<WipSplitPortionDto> Portions { get; set; } = new();
    public Guid RequestKey { get; set; } = Guid.NewGuid();
}

public class WipSplitPortionDto
{
    public decimal Quantity { get; set; }
    public decimal Weight { get; set; }
    public int? WarehouseLocationId { get; set; }
}

public class CreateScrapRecoveryDto
{
    public int ProductionRejectionId { get; set; }
    public int DestinationItemId { get; set; }
    public int? WIPBatchId { get; set; }
    public decimal RecoveryQuantity { get; set; }
    public decimal RecoveryWeight { get; set; }
    public int UomId { get; set; }
    public int WarehouseLocationId { get; set; }
}

public class BatchTraceabilityDto
{
    public int ProductionBatchId { get; set; }
    public string ProductionBatchNo { get; set; } = string.Empty;
    public List<string> WipBatchNos { get; set; } = new();
    public List<string> RawMaterialLotNumbers { get; set; } = new();
    public List<string> ParentBatchNos { get; set; } = new();
    public List<string> ChildBatchNos { get; set; } = new();
    public List<string> BundleNos { get; set; } = new();
}
