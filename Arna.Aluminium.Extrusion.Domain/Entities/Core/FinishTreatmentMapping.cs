using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class FinishTreatmentMapping : BaseEntity
{
    public int FinishMasterId { get; set; }
    public int SequenceNo { get; set; }
    public int TreatmentMasterId { get; set; }
    public string? StepDescription { get; set; }
}
