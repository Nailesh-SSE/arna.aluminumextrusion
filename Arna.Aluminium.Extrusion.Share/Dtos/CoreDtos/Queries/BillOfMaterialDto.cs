using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class BillOfMaterialItemDto
{
    public int Id { get; set; }
    public int BillOfMaterialId { get; set; }
    public int LineNo { get; set; }
    public int ComponentItemId { get; set; }
    public string ComponentItemCode { get; set; } = string.Empty;
    public string ComponentItemName { get; set; } = string.Empty;
    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }
    public decimal QuantityPerBase { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public decimal ScrapPercent { get; set; }
    public int? IssueStageProcessId { get; set; }
    public string? IssueStageProcessName { get; set; }
    public bool IsRequired { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class BOMDieAssignmentDto
{
    public int Id { get; set; }
    public int BillOfMaterialId { get; set; }
    public int DieId { get; set; }
    public string DieCode { get; set; } = string.Empty;
    public string? DieDescription { get; set; }
    public int PriorityNo { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class BillOfMaterialDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string BOMCode { get; set; } = string.Empty;
    public string BOMName { get; set; } = string.Empty;
    public int ParentItemId { get; set; }
    public string ParentItemCode { get; set; } = string.Empty;
    public string ParentItemName { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public string? ProfileCode { get; set; }
    public string? ProfileDescription { get; set; }
    public int VersionNo { get; set; }
    public decimal BaseQuantity { get; set; }
    public int BaseUomId { get; set; }
    public string BaseUomCode { get; set; } = string.Empty;
    public int? ProcessRouteId { get; set; }
    public string? ProcessRouteCode { get; set; }
    public string? ProcessRouteName { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public List<BillOfMaterialItemDto> Items { get; set; } = new();
    public List<BOMDieAssignmentDto> DieAssignments { get; set; } = new();
}
