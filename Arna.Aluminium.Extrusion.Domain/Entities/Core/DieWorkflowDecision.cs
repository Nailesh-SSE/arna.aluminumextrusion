namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public sealed class DieWorkflowDecision
{
    public long Id { get; set; }
    public string Stage { get; set; } = "";
    public int RecordId { get; set; }
    public string Changes { get; set; } = "";
    public DateTime SavedUtc { get; set; }
    public int SavedBy { get; set; }
    [System.ComponentModel.DataAnnotations.ConcurrencyCheck]
    public DateTime? RecoveredUtc { get; set; }
    public int? RecoveredBy { get; set; }
    public string? Action { get; set; }
    public string? Reason { get; set; }
}
