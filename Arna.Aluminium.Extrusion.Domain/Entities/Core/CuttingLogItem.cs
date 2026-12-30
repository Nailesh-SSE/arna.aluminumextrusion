using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class CuttingLogItem : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int CuttingLogId { get; set; }
    public int ProductionBatchId { get; set; }
    public decimal? InputWeight { get; set; }
    public decimal? OutputLengthMm { get; set; }
    public decimal? OutputWeight { get; set; }
    public int NoOfPieces { get; set; }
    public string? Remarks { get; set; }
}
