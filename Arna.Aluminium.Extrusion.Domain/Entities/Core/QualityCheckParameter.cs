using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class QualityCheckParameter : BaseEntity
{
    public int QualityCheckItemId { get; set; }
    public string ParameterName { get; set; } = string.Empty;
    public string? ExpectedSpec { get; set; }
    public string? MeasuredValue { get; set; }
    public bool IsPassed { get; set; } = true;
    public string? Remarks { get; set; }
}
