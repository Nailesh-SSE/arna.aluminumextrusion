using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProfileTolerance : BaseEntity
{
    public int ProfileDimensionId { get; set; }
    public decimal? LowerTolerance { get; set; }
    public decimal? UpperTolerance { get; set; }
    public string? ToleranceStandard { get; set; }
}
