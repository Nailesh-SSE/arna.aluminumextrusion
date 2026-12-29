using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProfileDimension : BaseEntity
{
    public int ProfileId { get; set; }
    public string DimensionCode { get; set; } = string.Empty;
    public string DimensionName { get; set; } = string.Empty;
    public decimal NominalValue { get; set; }
    public int UomId { get; set; }
    public int InspectionOrder { get; set; } = 1;
    public bool IsCritical { get; set; } = false;
}
