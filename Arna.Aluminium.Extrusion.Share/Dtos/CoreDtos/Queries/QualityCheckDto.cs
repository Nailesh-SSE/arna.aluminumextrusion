using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class QualityCheckParameterDto
{
    public int Id { get; set; }
    public int QualityCheckItemId { get; set; }
    public string ParameterName { get; set; } = string.Empty;
    public string? ExpectedSpec { get; set; }
    public string? MeasuredValue { get; set; }
    public bool IsPassed { get; set; } = true;
    public string? Remarks { get; set; }
}

public class QualityCheckItemDto
{
    public int Id { get; set; }
    public int QualityCheckId { get; set; }
    public int LineNo { get; set; }
    public int? GoodsReceiptItemId { get; set; }
    public int? RawMaterialLotId { get; set; }
    public int? ItemId { get; set; }
    public string? ItemCode { get; set; }
    public string? ItemName { get; set; }
    public string ItemType { get; set; } = "RAW_MATERIAL";
    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }
    public string? HeatNumber { get; set; }
    public string? LotNumber { get; set; }
    public int? DieId { get; set; }
    public string? DieCode { get; set; }
    public int? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public int? WarehouseLocationId { get; set; }
    public string? WarehouseLocationCode { get; set; }
    public decimal SampledQuantity { get; set; }
    public decimal AcceptedQuantity { get; set; }
    public decimal RejectedQuantity { get; set; }
    public decimal? AcceptedWeightKg { get; set; }
    public decimal? RejectedWeightKg { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public int? ReasonCodeId { get; set; }
    public string? ReasonCode { get; set; }
    public string? ReasonName { get; set; }
    public string Disposition { get; set; } = "PENDING";
    public bool IsReleasedToStock { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public List<QualityCheckParameterDto> Parameters { get; set; } = new();
}

public class QualityCheckDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string CheckNo { get; set; } = string.Empty;
    public string CheckType { get; set; } = "INWARD_MATERIAL";
    public int? GoodsReceiptId { get; set; }
    public string? GrnNo { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public int? DiePreparationId { get; set; }
    public string? PreparationNo { get; set; }
    public int? InspectorUserId { get; set; }
    public string? InspectorUserName { get; set; }
    public DateTime CheckDate { get; set; }
    public DateTime? InspectedDate { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public bool IsConditionalApproval { get; set; }
    public string? CertificateNo { get; set; }
    public string? AttachmentData { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public List<QualityCheckItemDto> Items { get; set; } = new();
    public List<int> ReturnIds { get; set; } = new();
    public List<string> ReturnNos { get; set; } = new();
}

