using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class MaterialIssueItemDto
{
    public int Id { get; set; }
    public int MaterialIssueId { get; set; }
    public string? IssueNo { get; set; }
    public int LineNo { get; set; }
    public int? MaterialRequestItemId { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int? RawMaterialLotId { get; set; }
    public string? LotNumber { get; set; }
    public string? HeatNumber { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int? WarehouseLocationId { get; set; }
    public string? WarehouseLocationCode { get; set; }
    public decimal IssuedQuantity { get; set; }
    public decimal? IssuedWeightKg { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class MaterialIssueDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string IssueNo { get; set; } = string.Empty;
    public int? MaterialRequestId { get; set; }
    public string? MaterialRequestNo { get; set; }
    public int? ProductionOrderId { get; set; }
    public string? ProductionOrderNo { get; set; }
    public int IssuedByUserId { get; set; }
    public string? IssuedByUserName { get; set; }
    public DateTime IssueDateTime { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public List<MaterialIssueItemDto> Items { get; set; } = new();
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}