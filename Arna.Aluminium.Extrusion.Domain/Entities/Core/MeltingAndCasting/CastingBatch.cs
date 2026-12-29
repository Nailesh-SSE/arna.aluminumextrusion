using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class CastingBatch : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public int MachineId { get; set; }
    public int AlloyId { get; set; }
    public decimal? Diameter { get; set; }
    public decimal? Weight { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int? OperatorUserId { get; set; }
    public int StatusId { get; set; }
    public int BilletCastMasterId { get; set; }
    public int? NoOfBillets { get; set; }
    public int? WarehouseLocationId { get; set; }
    public decimal? OutputQuantity { get; set; }
    public int OutputUomId { get; set; }
    public decimal? LossWeight { get; set; }
    public int? OutputLotId { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
