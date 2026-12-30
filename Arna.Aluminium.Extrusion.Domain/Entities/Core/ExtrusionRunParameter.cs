using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ExtrusionRunParameter : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ExtrusionRunId { get; set; }
    public int UomId { get; set; }
    public string ParameterCode { get; set; } = string.Empty;
    public decimal? TargetValue { get; set; }
    public decimal? ActualValue { get; set; }
    public DateTime RecordedOn { get; set; } = DateTime.UtcNow;
    public int? RecordedByUserId { get; set; }
}
