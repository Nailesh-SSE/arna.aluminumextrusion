using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class SurfaceTreatmentProcessLog : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int SurfaceTreatmentOrderId { get; set; }
    public int? MachineId { get; set; }
    public int SequenceNo { get; set; }
    public int TreatmentMasterId { get; set; }
    public int? OperatorUserId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? InputQuantity { get; set; }
    public decimal? OutputQuantity { get; set; }
    public decimal? InputWeight { get; set; }
    public decimal? OutputWeight { get; set; }
    public string? ParameterData { get; set; }
    public int StatusId { get; set; }
    public int SurfaceTreatmentItemId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
