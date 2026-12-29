using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class WarehouseLocation : BaseEntity
{
    public int WarehouseId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public string? LocationName { get; set; }
    public string? LocationType { get; set; }
}
