using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class HomogenizationTemperatureLog : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int HomogenizationBatchId { get; set; }
    public DateTime RecordedAt { get; set; }
    public int? ZoneNo { get; set; }
    public decimal Temperature { get; set; }
    public decimal? TargetTemperature { get; set; }
    public int? RecordedByUserId { get; set; }
}
