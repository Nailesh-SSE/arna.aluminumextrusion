using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ExtrusionRun : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string RunNo { get; set; } = string.Empty;
    public int PressMachineId { get; set; }
    public int DieId { get; set; }
    public int? OperatorUserId { get; set; }
    public int? SupervisorUserId { get; set; }
    public int StatusId { get; set; }
    public int ProductionOperationId { get; set; }
    public decimal? PressBilletDiameter { get; set; }
    public decimal? BilletLengthMm { get; set; }
    public decimal? PressExitTemperature { get; set; }
    public bool IsFinalConfirmation { get; set; } = false;
    public int? ClaimedByUserId { get; set; }
    public DateTime? ClaimedAtUtc { get; set; }

    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[]? RowVersion { get; set; }
}
