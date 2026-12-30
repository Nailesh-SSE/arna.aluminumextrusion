using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class Warehouse : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string WarehouseType { get; set; } = string.Empty;
}
