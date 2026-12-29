using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class PackingMaterial : BaseEntity
{
    public int ItemId { get; set; }
    public decimal? StandardTareWeight { get; set; }
    public int? TareWeightUomId { get; set; }
}
