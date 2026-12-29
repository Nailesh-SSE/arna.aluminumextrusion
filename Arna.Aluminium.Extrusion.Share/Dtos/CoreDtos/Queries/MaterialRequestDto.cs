using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class MaterialRequestItemDto
{
    public int Id { get; set; }
    public int MaterialRequestId { get; set; }
    public string? RequestNo { get; set; }
    public int LineNo { get; set; }
    public int? ProductionOrderItemId { get; set; }
    public int? BillOfMaterialItemId { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }
    public decimal? RequestedQuantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public decimal? RequestedWeight { get; set; }
    public int? RequiredByProcessId { get; set; }
    public string? RequiredByProcessName { get; set; }
    public DateTime? RequiredByDate { get; set; }
    public int Priority { get; set; } = 1;
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class MaterialRequestDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string RequestNo { get; set; } = string.Empty;
    public int? ProductionOrderId { get; set; }
    public string? ProductionOrderNo { get; set; }
    public int RequestedByUserId { get; set; }
    public string? RequestedByUserName { get; set; }
    public DateTime RequestDate { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public List<MaterialRequestItemDto> Items { get; set; } = new();
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
}