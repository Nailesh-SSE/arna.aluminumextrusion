using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class MeltingBatch : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int MachineId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string HeatNo { get; set; } = string.Empty;
    public int TargetAlloyId { get; set; }
    public int? ActualAlloyId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int? OperatorUserId { get; set; }
    public int? SupervisorUserId { get; set; }
    public decimal TotalInputWeight { get; set; }
    public decimal TotalOutputWeight { get; set; }
    public decimal RejectedWeight { get; set; }
    public int StatusId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
