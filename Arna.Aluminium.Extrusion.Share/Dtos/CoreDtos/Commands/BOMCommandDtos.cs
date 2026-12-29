using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateBillOfMaterialDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string BOMCode { get; set; } = string.Empty;
    public string BOMName { get; set; } = string.Empty;
    public int ParentItemId { get; set; }
    public int? ProfileId { get; set; }
    public int VersionNo { get; set; } = 1;
    public decimal BaseQuantity { get; set; } = 1000m;
    public int BaseUomId { get; set; }
    public int? ProcessRouteId { get; set; }
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow.Date;
    public DateTime? EffectiveTo { get; set; }
    public int StatusId { get; set; }
    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; } = 1;
    public List<CreateBillOfMaterialItemDto> Items { get; set; } = new();
    public List<CreateBOMDieAssignmentDto> DieAssignments { get; set; } = new();
}

public class UpdateBillOfMaterialDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string BOMCode { get; set; } = string.Empty;
    public string BOMName { get; set; } = string.Empty;
    public int ParentItemId { get; set; }
    public int? ProfileId { get; set; }
    public int VersionNo { get; set; } = 1;
    public decimal BaseQuantity { get; set; } = 1000m;
    public int BaseUomId { get; set; }
    public int? ProcessRouteId { get; set; }
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow.Date;
    public DateTime? EffectiveTo { get; set; }
    public int StatusId { get; set; }
    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; } = 1;
    public List<UpdateBillOfMaterialItemDto> Items { get; set; } = new();
    public List<UpdateBOMDieAssignmentDto> DieAssignments { get; set; } = new();
}

public class CreateBillOfMaterialItemDto
{
    public int LineNo { get; set; }
    public int ComponentItemId { get; set; }
    public int? AlloyId { get; set; }
    public decimal QuantityPerBase { get; set; }
    public int UomId { get; set; }
    public decimal ScrapPercent { get; set; } = 0m;
    public int? IssueStageProcessId { get; set; }
    public bool IsRequired { get; set; } = true;
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateBillOfMaterialItemDto
{
    public int Id { get; set; }
    public int LineNo { get; set; }
    public int ComponentItemId { get; set; }
    public int? AlloyId { get; set; }
    public decimal QuantityPerBase { get; set; }
    public int UomId { get; set; }
    public decimal ScrapPercent { get; set; } = 0m;
    public int? IssueStageProcessId { get; set; }
    public bool IsRequired { get; set; } = true;
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class CreateBOMDieAssignmentDto
{
    public int DieId { get; set; }
    public int PriorityNo { get; set; } = 1;
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow.Date;
    public DateTime? EffectiveTo { get; set; }
    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
}

public class UpdateBOMDieAssignmentDto
{
    public int Id { get; set; }
    public int DieId { get; set; }
    public int PriorityNo { get; set; } = 1;
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow.Date;
    public DateTime? EffectiveTo { get; set; }
    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}
