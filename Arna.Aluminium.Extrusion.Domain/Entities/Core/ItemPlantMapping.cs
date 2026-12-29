using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ItemPlantMapping : BaseEntity
{
    public int ItemId { get; set; }
    public int PlantId { get; set; }
    public bool IsManufactured { get; set; } = false;
    public bool IsPurchased { get; set; } = false;
    public bool IsStocked { get; set; } = true;
}
