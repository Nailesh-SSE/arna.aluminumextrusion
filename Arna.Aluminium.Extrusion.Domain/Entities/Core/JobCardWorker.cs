using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

/// <summary>
/// Represents a shop-floor worker assigned to a Job Card by the Team Head or Supervisor.
/// </summary>
public class JobCardWorker : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int JobCardId { get; set; }
    public int? ProductionOperationId { get; set; }
    public int UserId { get; set; }
    public string RoleType { get; set; } = "WORKER";
    public int? AssignedByUserId { get; set; }
    public decimal? AllocatedQuantity { get; set; }
}
