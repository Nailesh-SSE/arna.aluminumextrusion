namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class SurfaceTreatmentOrderDto
{
    public int Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int FinishMasterId { get; set; }
    public int TreatmentMasterId { get; set; }
    public int? VendorSupplierId { get; set; }
    public int ProductionOperationId { get; set; }
    public bool IsOutsourced { get; set; }
    public DateOnly? RequiredDate { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}

public class CreateSurfaceTreatmentOrderDto
{
    public int? SalesOrderId { get; set; }
    public int FinishMasterId { get; set; }
    public int TreatmentMasterId { get; set; }
    public int? VendorSupplierId { get; set; }
    public int ProductionOperationId { get; set; }
    public bool IsOutsourced { get; set; }
    public DateOnly? RequiredDate { get; set; }
    public Guid RequestKey { get; set; } = Guid.NewGuid();
    public List<CreateSurfaceTreatmentItemDto> Items { get; set; } = new();
}

public class CreateSurfaceTreatmentItemDto
{
    public int SourceWIPBatchId { get; set; }
    public decimal InputQuantity { get; set; }
    public decimal InputWeight { get; set; }
    public string? RequiredColourCode { get; set; }
}

public class CompleteSurfaceTreatmentItemDto
{
    public int SurfaceTreatmentItemId { get; set; }
    public decimal OutputQuantity { get; set; }
    public decimal OutputWeight { get; set; }
    public decimal CoatingWeight { get; set; }
    public decimal RejectedQuantity { get; set; }
    public decimal RejectedWeight { get; set; }
    public int? RejectionReasonCodeId { get; set; }
}

public class SurfaceVendorMovementDto
{
    public int Id { get; set; }
    public int SurfaceTreatmentItemId { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public int? DispatchId { get; set; }
    public string DocumentNo { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Weight { get; set; }
    public DateTime MovementDateTime { get; set; }
}

public class RecordSurfaceVendorMovementDto
{
    public int SurfaceTreatmentItemId { get; set; }
    public string MovementType { get; set; } = "DISPATCH"; // DISPATCH | RETURN
    public int? DispatchId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Weight { get; set; }
    public Guid RequestKey { get; set; } = Guid.NewGuid();
}
