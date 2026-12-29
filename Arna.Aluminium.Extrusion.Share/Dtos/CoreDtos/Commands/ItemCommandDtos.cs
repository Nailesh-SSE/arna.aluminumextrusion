using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateItemPlantMappingDto
{
    public int? Id { get; set; }
    public int PlantId { get; set; }
    public bool IsManufactured { get; set; } = false;
    public bool IsPurchased { get; set; } = false;
    public bool IsStocked { get; set; } = true;
    public bool IsActive { get; set; } = true;
}

public class UpdateItemPlantMappingDto
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public int PlantId { get; set; }
    public bool IsManufactured { get; set; } = false;
    public bool IsPurchased { get; set; } = false;
    public bool IsStocked { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class CreatePackingMaterialDto
{
    public decimal? StandardTareWeight { get; set; }
    public int? TareWeightUomId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdatePackingMaterialDto
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public decimal? StandardTareWeight { get; set; }
    public int? TareWeightUomId { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class CreateItemMasterDto
{
    public int BranchId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int UomId { get; set; }
    public int? CategoryId { get; set; }
    public string ItemType { get; set; } = "RAW_MATERIAL";
    public bool IsLotTracked { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public List<CreateItemPlantMappingDto> PlantMappings { get; set; } = new();
    public CreatePackingMaterialDto? PackingDetails { get; set; }
}

public class UpdateItemMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int UomId { get; set; }
    public int? CategoryId { get; set; }
    public string ItemType { get; set; } = "RAW_MATERIAL";
    public bool IsLotTracked { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public List<UpdateItemPlantMappingDto> PlantMappings { get; set; } = new();
    public UpdatePackingMaterialDto? PackingDetails { get; set; }
}
