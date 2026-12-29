namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class PackingOrderDto
{
    public int Id { get; set; }
    public string PackingOrderNo { get; set; } = string.Empty;
    public int ProductionOrderId { get; set; }
    public int? SalesOrderId { get; set; }
    public DateOnly? PlannedDate { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}

public class CreatePackingOrderDto
{
    public int ProductionOrderId { get; set; }
    public int? SalesOrderId { get; set; }
    public DateOnly? PlannedDate { get; set; }
    public Guid RequestKey { get; set; } = Guid.NewGuid();
    public List<CreatePackingOrderItemDto> Items { get; set; } = new();
}

public class CreatePackingOrderItemDto
{
    public int QualityReleaseId { get; set; }
    public int ItemId { get; set; }
    public int PackingTypeId { get; set; }
    public int? PackingSpecificationId { get; set; }
    public decimal RequiredQuantity { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public string? CustomerSpecification { get; set; }
}

public class BundleDto
{
    public int Id { get; set; }
    public string BundleNo { get; set; } = string.Empty;
    public int PackingOrderId { get; set; }
    public int PackingOrderItemId { get; set; }
    public int ProductionBatchId { get; set; }
    public int ItemId { get; set; }
    public decimal Quantity { get; set; }
    public decimal NetWeight { get; set; }
    public decimal GrossWeight { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string? BarcodeValue { get; set; }
}

public class CreateBundleDto
{
    public int PackingOrderItemId { get; set; }
    public decimal Quantity { get; set; }
    public decimal NetWeight { get; set; }
    public decimal GrossWeight { get; set; }
    public decimal TareWeight { get; set; }
    public string BarcodeType { get; set; } = "QR";
}

public class RecordPackingMaterialUsageDto
{
    public int BundleId { get; set; }
    public int PackingMaterialId { get; set; }
    public int StockBalanceId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal? Weight { get; set; }
    public Guid RequestKey { get; set; } = Guid.NewGuid();
}

public class VerifyBundleDto
{
    public int BundleId { get; set; }
    public string ResultStatus { get; set; } = "PASS"; // PASS | FAIL | HOLD
    public decimal? VerifiedQuantity { get; set; }
    public decimal? VerifiedWeight { get; set; }
}

public class FinishedGoodsReceiptDto
{
    public int Id { get; set; }
    public string ReceiptNo { get; set; } = string.Empty;
    public int ProductionOrderId { get; set; }
    public int WarehouseId { get; set; }
    public int WarehouseLocationId { get; set; }
    public DateTime? ReceiptDateTime { get; set; }
    public int StatusId { get; set; }
    public int ItemCount { get; set; }
}

public class CreateFinishedGoodsReceiptDto
{
    public int ProductionOrderId { get; set; }
    public int WarehouseId { get; set; }
    public int WarehouseLocationId { get; set; }
    public List<int> BundleIds { get; set; } = new();
}

public class MoveFinishedGoodsBundleDto
{
    public int BundleId { get; set; }
    public int WarehouseId { get; set; }
    public int ToLocationId { get; set; }
    public Guid RequestKey { get; set; } = Guid.NewGuid();
}
