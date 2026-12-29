using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ItemPlantMappingDto
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public int PlantId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public bool IsManufactured { get; set; }
    public bool IsPurchased { get; set; }
    public bool IsStocked { get; set; }
    public bool IsActive { get; set; }
}

public class PackingMaterialDto
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public decimal? StandardTareWeight { get; set; }
    public int? TareWeightUomId { get; set; }
    public string? TareWeightUomCode { get; set; }
    public bool IsActive { get; set; }
}

public class ItemMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public string UomName { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public string? CategoryCode { get; set; }
    public string? CategoryName { get; set; }
    public string ItemType { get; set; } = string.Empty;
    public bool IsLotTracked { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public List<ItemPlantMappingDto> PlantMappings { get; set; } = new();
    public PackingMaterialDto? PackingDetails { get; set; }
}
