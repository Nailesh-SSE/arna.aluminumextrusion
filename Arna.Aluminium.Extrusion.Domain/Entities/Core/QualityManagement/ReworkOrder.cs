using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ReworkOrder : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string ReworkNo { get; set; } = string.Empty;
    public int NonConformanceId { get; set; }
    public int ProductionBatchId { get; set; }
    public int ReworkProcessId { get; set; }
    public decimal PlannedQuantity { get; set; }
    public int PlannedByUserId { get; set; }
    public int StatusId { get; set; }
    public int SourceWIPBatchId { get; set; }
    public int UomId { get; set; }
    public decimal PlannedWeight { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
