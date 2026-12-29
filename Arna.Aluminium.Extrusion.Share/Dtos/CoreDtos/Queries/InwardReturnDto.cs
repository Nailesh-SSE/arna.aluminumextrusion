using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class InwardReturnItemDto
{
    public int Id { get; set; }
    public int InwardReturnId { get; set; }
    public int LineNo { get; set; }
    public int? QualityCheckItemId { get; set; }
    public int? RawMaterialLotId { get; set; }
    public string? LotNumber { get; set; }
    public string? HeatNumber { get; set; }
    public int? ItemId { get; set; }
    public string? ItemCode { get; set; }
    public string? ItemName { get; set; }
    public int? DieId { get; set; }
    public string? DieCode { get; set; }
    public decimal ReturnQuantity { get; set; }
    public decimal? ReturnWeightKg { get; set; }
    public int? ReasonCodeId { get; set; }
    public string? ReasonCode { get; set; }
    public string? ReasonName { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}

public class InwardReturnDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string ReturnNo { get; set; } = string.Empty;
    public string ReturnType { get; set; } = "MATERIAL_RETURN";
    public int? QualityCheckId { get; set; }
    public string? CheckNo { get; set; }
    public int? GoodsReceiptId { get; set; }
    public string? GrnNo { get; set; }
    public int SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; }
    public DateTime? DispatchedDate { get; set; }
    public string? VehicleNumber { get; set; }
    public string? GatePassNo { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public int? ApprovedByUserId { get; set; }
    public string? ApprovedByUserName { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public List<InwardReturnItemDto> Items { get; set; } = new();
}

