using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProfilePlantMapping : BaseEntity
{
    public int ProfileId { get; set; }
    public int PlantId { get; set; }
    public int? DefaultProcessRouteId { get; set; }
}
