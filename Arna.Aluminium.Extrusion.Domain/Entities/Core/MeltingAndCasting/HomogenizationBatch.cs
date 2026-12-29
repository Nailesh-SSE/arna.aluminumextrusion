using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class HomogenizationBatch : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public int FurnaceMachineProcessId { get; set; }
    public decimal TargetTemperature { get; set; }
    public int TargetSoakTimeMinutes { get; set; }
    public decimal? ActualPeakTemperature { get; set; }
    public int? ActualSoakTimeMinutes { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int OperatorUserId { get; set; }
    public int StatusId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
