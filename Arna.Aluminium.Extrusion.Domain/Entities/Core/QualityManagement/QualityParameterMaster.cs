using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class QualityParameterMaster : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string ParameterCode { get; set; } = string.Empty;
    public string ParameterName { get; set; } = string.Empty;
    public string ParameterType { get; set; } = string.Empty;
    public int? DefaultUomId { get; set; }
    public string? Description { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
